namespace AddisEats.Api.Storage;

public class LocalFileStorage : IFileStorage
{
    private readonly string _rootPath;
    private readonly ILogger<LocalFileStorage> _logger;

    public LocalFileStorage(IConfiguration config, IHostEnvironment env, ILogger<LocalFileStorage> logger)
    {
        _logger = logger;
        var configured = config["Storage:RootPath"] ?? "../addis-eats-uploads";
        _rootPath = Path.GetFullPath(Path.Combine(env.ContentRootPath, configured));
        Directory.CreateDirectory(_rootPath);
    }

    public async Task<string> SaveAsync(Stream content, string extension, CancellationToken ct = default)
    {
        var safeFileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var fullPath = GetSafePath(safeFileName);

        await using var fileStream = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        await content.CopyToAsync(fileStream, ct);

        _logger.LogInformation("Stored uploaded file {StoredFileName}", safeFileName);
        return safeFileName;
    }

    public Task<Stream?> OpenReadAsync(string storedFileName, CancellationToken ct = default)
    {
        var fullPath = GetSafePath(storedFileName);
        if (!File.Exists(fullPath))
        {
            return Task.FromResult<Stream?>(null);
        }

        Stream stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        return Task.FromResult<Stream?>(stream);
    }

    public Task DeleteAsync(string storedFileName, CancellationToken ct = default)
    {
        var fullPath = GetSafePath(storedFileName);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
            _logger.LogInformation("Deleted replaced file {StoredFileName}", storedFileName);
        }

        return Task.CompletedTask;
    }

    private string GetSafePath(string fileName)
    {
        var cleanName = Path.GetFileName(fileName);
        var fullPath = Path.GetFullPath(Path.Combine(_rootPath, cleanName));
        if (!fullPath.StartsWith(_rootPath, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Invalid storage filename.");
        }

        return fullPath;
    }
}