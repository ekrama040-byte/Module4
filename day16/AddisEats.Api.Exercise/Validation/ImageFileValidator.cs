using AddisEats.Api.Errors;

namespace AddisEats.Api.Validation;

public static class ImageFileValidator
{
    public const long MaxBytes = 5 * 1024 * 1024; // 5 MB

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg", "image/png", "image/webp"
    };

    public static Task<Error?> ValidateAsync(IFormFile? file, CancellationToken ct = default)
    {
        if (file is null || file.Length == 0)
        {
            return Task.FromResult<Error?>(new Error(
                "FILE_EMPTY", StatusCodes.Status400BadRequest,
                "Empty file", "An image file with non-zero length is required."));
        }

        if (file.Length > MaxBytes)
        {
            return Task.FromResult<Error?>(new Error(
                "FILE_TOO_LARGE", StatusCodes.Status413PayloadTooLarge,
                "File too large", "Image files cannot exceed 5 MB."));
        }

        var ext = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext))
        {
            return Task.FromResult<Error?>(new Error(
                "INVALID_FILE_EXTENSION", StatusCodes.Status400BadRequest,
                "Invalid file extension", "Only .jpg, .jpeg, .png, and .webp files are allowed."));
        }

        if (string.IsNullOrWhiteSpace(file.ContentType) || !AllowedContentTypes.Contains(file.ContentType))
        {
            return Task.FromResult<Error?>(new Error(
                "INVALID_CONTENT_TYPE", StatusCodes.Status400BadRequest,
                "Invalid content type", "Content-Type must be image/jpeg, image/png, or image/webp."));
        }

        return Task.FromResult<Error?>(null);
    }

    public static async Task<Error?> ValidateSignatureAndRewindAsync(Stream stream, CancellationToken ct = default)
    {
        var header = new byte[12];
        var bytesRead = await stream.ReadAsync(header.AsMemory(0, header.Length), ct);

        var isJpeg = bytesRead >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        var isPng = bytesRead >= 8 &&
                    header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 &&
                    header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A;
        var isWebp = bytesRead >= 12 &&
                     header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46 &&
                     header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50;

        if (!isJpeg && !isPng && !isWebp)
        {
            return new Error(
                "INVALID_FILE_SIGNATURE", StatusCodes.Status400BadRequest,
                "Invalid file signature", "File contents do not match a supported JPEG, PNG, or WebP image.");
        }

        // Rewind stream so LocalFileStorage saves from byte 0 (Exercise 5)
        stream.Position = 0;
        return null;
    }
}