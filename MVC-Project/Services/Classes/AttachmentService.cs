using Microsoft.AspNetCore.StaticFiles;
using MVC_Project.Services.Interfaces;

namespace MVC_Project.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxFileSize = 5 * 1024 * 1024;

        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png"
        };

        private readonly string _membersDirectory;
        private readonly FileExtensionContentTypeProvider _contentTypeProvider = new();
        private readonly ILogger<AttachmentService> _logger;

        public AttachmentService(IWebHostEnvironment environment, ILogger<AttachmentService> logger)
        {
            var webRootPath = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");
            _membersDirectory = Path.Combine(webRootPath, "files", "members");
            _logger = logger;
        }

        public async Task<(bool IsValid, string? FileName)> UploadAsync(IFormFile? file, CancellationToken ct = default)
        {
            if (file is null)
                return (true, null);

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (file.Length == 0 || file.Length > MaxFileSize || !AllowedExtensions.Contains(extension) || string.IsNullOrEmpty(extension))
                return (false, null);

            Directory.CreateDirectory(_membersDirectory);

            var fileName = $"{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(_membersDirectory, fileName);

            try
            {
                await using var fileStream = new FileStream(
                    filePath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None,
                    bufferSize: 81920,
                    useAsync: true);

                await file.CopyToAsync(fileStream, ct);
                return (true, fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to upload member photo {FileName}", fileName);
                return (false, null);
            }
        }

        public Task<(Stream? Content, string? ContentType)> GetFileAsync(string? fileName, CancellationToken ct = default)
        {
            if (!IsSafeFileName(fileName))
                return Task.FromResult<(Stream?, string?)>((null, null));

            var filePath = Path.Combine(_membersDirectory, fileName!);
            if (!File.Exists(filePath))
                return Task.FromResult<(Stream?, string?)>((null, null));

            try
            {
                var stream = new FileStream(
                    filePath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read,
                    bufferSize: 81920,
                    useAsync: true);

                _contentTypeProvider.TryGetContentType(filePath, out var contentType);
                return Task.FromResult<(Stream?, string?)>((stream, contentType ?? "application/octet-stream"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get member photo {FileName}", fileName);
                return Task.FromResult<(Stream?, string?)>((null, null));
            }
        }

        public Task<bool> DeleteAsync(string? fileName, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return Task.FromResult(true);

            if (!IsSafeFileName(fileName))
                return Task.FromResult(false);

            try
            {
                var filePath = Path.Combine(_membersDirectory, fileName);
                if (File.Exists(filePath))
                    File.Delete(filePath);

                return Task.FromResult(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete the file {FileName}", fileName);
                return Task.FromResult(false);
            }
        }

        private static bool IsSafeFileName(string? fileName)
        {
            return !string.IsNullOrWhiteSpace(fileName)
                && string.Equals(Path.GetFileName(fileName), fileName, StringComparison.Ordinal)
                && !fileName.Contains(Path.DirectorySeparatorChar)
                && !fileName.Contains(Path.AltDirectorySeparatorChar);
        }
    }
}
