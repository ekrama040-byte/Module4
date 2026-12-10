public class HealthController : ControllerBase
{
    private readonly IHostEnvironment _env;
    private readonly IClock _clock;

    public HealthController(IHostEnvironment env, IClock clock)
    {
        _env = env;
        _clock = clock;
    }

    [HttpGet]
    public IActionResult Get() => Ok(new
    {
        utcTime = _clock.UtcNow,
        environment = _env.EnvironmentName
    });
}