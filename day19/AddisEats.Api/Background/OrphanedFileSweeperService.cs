using AddisEats.Api.Services;

namespace AddisEats.Api.Background;

public class OrphanedFileSweeperService : BackgroundService
{
    private static readonly TimeSpan SweepInterval = TimeSpan.FromHours(1);
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly string _uploadsRoot;
    private readonly ILogger<OrphanedFileSweeperService> _logger;

    public OrphanedFileSweeperService(
        IServiceScopeFactory scopeFactory,
        IConfiguration config,
        IHostEnvironment env,
        ILogger<OrphanedFileSweeperService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        var configured = config["Storage:RootPath"] ?? "../addis-eats-uploads";
        _uploadsRoot = Path.GetFullPath(Path.Combine(env.ContentRootPath, configured));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(SweepInterval, stoppingToken);
                await SweepOrphansAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("OrphanedFileSweeperService stopping cleanly.");
                break;
            }
        }
    }

    private Task SweepOrphansAsync(CancellationToken ct)
    {
        if (!Directory.Exists(_uploadsRoot))
        {
            return Task.CompletedTask;
        }

        using var scope = _scopeFactory.CreateScope();
        var restaurantService = scope.ServiceProvider.GetRequiredService<IRestaurantService>();
        var referencedFiles = restaurantService.GetReferencedPhotoFileNames();

        var deleted = 0;
        foreach (var filePath in Directory.EnumerateFiles(_uploadsRoot))
        {
            ct.ThrowIfCancellationRequested();
            var fileName = Path.GetFileName(filePath);
            if (!referencedFiles.Contains(fileName))
            {
                File.Delete(filePath);
                deleted++;
            }
        }

        _logger.LogInformation("Orphaned file sweep completed. Deleted={DeletedCount}", deleted);
        return Task.CompletedTask;
    }
}
