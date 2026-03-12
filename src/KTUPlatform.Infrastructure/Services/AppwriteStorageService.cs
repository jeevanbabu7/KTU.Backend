using Appwrite;
using Appwrite.Services;
using Appwrite.Models;
using KTUPlatform.Application.Common.Interfaces;
using KTUPlatform.Application.Common.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace KTUPlatform.Infrastructure.Services;

public class AppwriteStorageService : IAppwriteStorageService
{
    private readonly Storage _storage;
    private readonly IConfiguration _configuration;

    public AppwriteStorageService(IConfiguration configuration)
    {
        _configuration = configuration;

        var client = new Client()
            .SetEndpoint(configuration["Appwrite:Endpoint"] ?? "https://cloud.appwrite.io/v1")
            .SetProject(configuration["Appwrite:ProjectId"] ?? "")
            .SetKey(configuration["Appwrite:ApiKey"] ?? "");

        _storage = new Storage(client);
    }

    public async Task<Result<FileUploadResult>> UploadFileAsync(
        IFormFile file,
        string bucketId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (file == null || file.Length == 0)
            {
                return Result<FileUploadResult>.Failure("File is required");
            }

            using var stream = file.OpenReadStream();
            var fileId = ID.Unique();

            var uploadedFile = await _storage.CreateFile(
                bucketId: bucketId,
                fileId: fileId,
                file: InputFile.FromStream(stream, file.FileName, file.ContentType)
            );

            var fileUrl = $"{_configuration["Appwrite:Endpoint"]}/storage/buckets/{bucketId}/files/{uploadedFile.Id}/view?project={_configuration["Appwrite:ProjectId"]}";

            var result = new FileUploadResult
            {
                FileId = uploadedFile.Id,
                FileName = uploadedFile.Name,
                FileUrl = fileUrl,
                FileSize = uploadedFile.SizeOriginal,
                FileType = uploadedFile.MimeType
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
            await _storage.DeleteFile(bucketId, fileId);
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
            var file = await _storage.GetFile(bucketId, fileId);
            var fileUrl = $"{_configuration["Appwrite:Endpoint"]}/storage/buckets/{bucketId}/files/{file.Id}/view?project={_configuration["Appwrite:ProjectId"]}";
            return Result<string>.Success(fileUrl);
        }
        catch (Exception ex)
        {
            return Result<string>.Failure($"Failed to get file URL: {ex.Message}");
        }
    }
}
