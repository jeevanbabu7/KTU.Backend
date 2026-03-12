using KTUPlatform.Application.Common.Models;
using Microsoft.AspNetCore.Http;

namespace KTUPlatform.Application.Common.Interfaces;

public interface IAppwriteStorageService
{
    Task<Result<FileUploadResult>> UploadFileAsync(
        IFormFile file,
        string bucketId,
        CancellationToken cancellationToken = default);

    Task<Result<bool>> DeleteFileAsync(
        string fileId,
        string bucketId,
        CancellationToken cancellationToken = default);

    Task<Result<string>> GetFileUrlAsync(
        string fileId,
        string bucketId,
        CancellationToken cancellationToken = default);
}
