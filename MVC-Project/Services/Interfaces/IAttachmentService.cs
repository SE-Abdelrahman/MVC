using Microsoft.AspNetCore.Http;

namespace MVC_Project.Services.Interfaces
{
    public interface IAttachmentService
    {
        Task<(bool IsValid, string? FileName)> UploadAsync(IFormFile? file, CancellationToken ct = default);

        Task<(Stream? Content, string? ContentType)> GetFileAsync(string? fileName, CancellationToken ct = default);

        Task<bool> DeleteAsync(string? fileName, CancellationToken ct = default);
    }
}
