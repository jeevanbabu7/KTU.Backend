using Appwrite;
using Appwrite.Services;
using Appwrite.Models;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace KTUPlatform.Infrastructure.Services;

public class AppwriteStorageService : IAppwriteStorageService
{
    private readonly Storage _storage;
    private readonly IConfiguration _configuration;
    private readonly string _endpoint;
    private readonly string _projectId;

    public AppwriteStorageService(IConfiguration configuration)
    {
        _configuration = configuration;
        _endpoint = configuration["Appwrite:Endpoint"] ?? "https://cloud.appwrite.io/v1";
        _projectId = configuration["Appwrite:ProjectId"] ?? string.Empty;
        var apiKey = configuration["Appwrite:ApiKey"] ?? string.Empty;

        var client = new Client()
            .SetEndpoint(_endpoint)
            .SetProject(_projectId)
            .SetKey(apiKey);

        _storage = new Storage(client);
    }

    public async Task<Result<FileUploadResult>> UploadFileAsync(
        IFormFile file,
        string bucketId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var resolvedBucketId = ResolveBucketId(bucketId);
            if (string.IsNullOrWhiteSpace(resolvedBucketId))
            {
                return Result<FileUploadResult>.Failure("Appwrite bucket id is not configured.");
            }

            if (file == null || file.Length == 0)
            {
                return Result<FileUploadResult>.Failure("File is required");
            }

            using var stream = file.OpenReadStream();
            var fileId = ID.Unique();
            var safeFileName = string.IsNullOrWhiteSpace(file.FileName)
                ? $"{fileId}.bin"
                : Path.GetFileName(file.FileName);
            var contentType = string.IsNullOrWhiteSpace(file.ContentType)
                ? "application/octet-stream"
                : file.ContentType;
            var permissions = new List<string>();

            var uploadedFile = await _storage.CreateFile(
                bucketId: resolvedBucketId,
                fileId: fileId,
                file: InputFile.FromStream(stream, safeFileName, contentType),
                permissions: permissions
            );

            if (uploadedFile == null)
            {
                return Result<FileUploadResult>.Failure("File upload failed: Appwrite returned no file metadata.");
            }

            var fileUrl = $"{_endpoint}/storage/buckets/{resolvedBucketId}/files/{uploadedFile.Id}/view?project={_projectId}";

            var result = new FileUploadResult
            {
                FileId = uploadedFile.Id,
                FileName = uploadedFile.Name,
                FileUrl = fileUrl,
                FileSize = uploadedFile.SizeOriginal,
                FileType = uploadedFile.MimeType ?? contentType
            };

            return Result<FileUploadResult>.Success(result);
        }
        catch (Exception ex)
        {
            return Result<FileUploadResult>.Failure($"Failed to upload file: {ex.Message}");
        }
    }

    public async Task<Result<bool>> DeleteFileAsync(
        string fileId,
        string bucketId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var resolvedBucketId = ResolveBucketId(bucketId);
            if (string.IsNullOrWhiteSpace(resolvedBucketId))
            {
                return Result<bool>.Failure("Appwrite bucket id is not configured.");
            }

            await _storage.DeleteFile(resolvedBucketId, fileId);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"Failed to delete file: {ex.Message}");
        }
    }

    public async Task<Result<string>> GetFileUrlAsync(
        string fileId,
        string bucketId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var resolvedBucketId = ResolveBucketId(bucketId);
            if (string.IsNullOrWhiteSpace(resolvedBucketId))
            {
                return Result<string>.Failure("Appwrite bucket id is not configured.");
            }

            var file = await _storage.GetFile(resolvedBucketId, fileId);
            var fileUrl = $"{_endpoint}/storage/buckets/{resolvedBucketId}/files/{file.Id}/view?project={_projectId}";
            return Result<string>.Success(fileUrl);
        }
        catch (Exception ex)
        {
            return Result<string>.Failure($"Failed to get file URL: {ex.Message}");
        }
    }

    private string ResolveBucketId(string bucketId)
    {
        var defaultBucketId = _configuration["Appwrite:BucketId"];
        if (string.IsNullOrWhiteSpace(bucketId))
        {
            return defaultBucketId ?? string.Empty;
        }

        // Support logical names from handlers while keeping a single configured bucket by default.
        return bucketId switch
        {
            "notes" => _configuration["Appwrite:NotesBucketId"] ?? defaultBucketId ?? string.Empty,
            "question-papers" => _configuration["Appwrite:QuestionPapersBucketId"] ?? defaultBucketId ?? string.Empty,
            _ => bucketId
        };
    }
}
