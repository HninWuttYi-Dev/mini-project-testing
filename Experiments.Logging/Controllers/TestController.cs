using Experiments.Logging.Services;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Experiments.Logging.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    private readonly ILogger<TestController> _logger;
    private readonly OrderService _orderService;

    public TestController(ILogger<TestController> logger, OrderService orderService)
    {
        _logger = logger;
        _orderService = orderService;
    }

    [HttpGet("info")]
    public IActionResult TestInfoLog()
    {
        _logger.LogInformation("TestInfoLog => Information level log from ILogger");
        Log.Information("TestInfoLog => Information level log from static Log");
        return Ok("Information log test completed");
    }

    [HttpGet("warning")]
    public IActionResult TestWarningLog()
    {
        _logger.LogWarning("TestWarningLog => Warning level log from ILogger");
        Log.Warning("TestWarningLog => Warning level log from static Log");
        return Ok("Warning log test completed");
    }

    [HttpGet("error")]
    public IActionResult TestErrorLog()
    {
        try
        {
            throw new InvalidOperationException("This is a test exception for error logging");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "TestErrorLog => Error level log with exception from ILogger");
            Log.Error(ex, "TestErrorLog => Error level log with exception from static Log");
        }

        return Ok("Error log test completed");
    }

    [HttpGet("mixed")]
    public IActionResult TestMixedLogging()
    {
        _orderService.ProcessOrder(1001, "John Doe");
        EmailService.SendEmail("test@example.com", "Test Email");

        return Ok("Mixed logging test completed");
    }
}
