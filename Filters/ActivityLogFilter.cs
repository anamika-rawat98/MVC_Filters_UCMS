using Microsoft.AspNetCore.Mvc.Filters;

namespace Assignment_3.Filters;

// Tracks which action ran, when it started/ended, and how long it took.
// This is used for simple auditing/performance monitoring.
public sealed class ActivityLogFilter : IActionFilter
{
    private const string StartTimeKey = "ActivityLogFilter.StartTimeUtc";
    private readonly ILogger<ActivityLogFilter> _logger;

    public ActivityLogFilter(ILogger<ActivityLogFilter> logger)
    {
        _logger = logger;
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        // If you haven't added login/auth yet, everyone is just "Guest".
        var userName = context.HttpContext.User.Identity?.IsAuthenticated == true
            ? (context.HttpContext.User.Identity?.Name ?? "User")
            : "Guest";

        // MVC sets these route values automatically.
        var controller = context.RouteData.Values["controller"]?.ToString() ?? "Controller";
        var action = context.RouteData.Values["action"]?.ToString() ?? "Action";
        var startedAtUtc = DateTime.UtcNow;

        // Save the start time so we can calculate duration in OnActionExecuted.
        context.HttpContext.Items[StartTimeKey] = startedAtUtc;

        _logger.LogInformation($"START | {userName} | {controller}/{action} | {startedAtUtc:O}");
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        var controller = context.RouteData.Values["controller"]?.ToString() ?? "Controller";
        var action = context.RouteData.Values["action"]?.ToString() ?? "Action";
        var endedAtUtc = DateTime.UtcNow;
        var success = context.Exception is null;

        // If something went really wrong and we didn't have a start time, duration stays 0ms.
        var durationMs = 0d;
        if (context.HttpContext.Items[StartTimeKey] is DateTime startedAtUtc)
        {
            durationMs = (endedAtUtc - startedAtUtc).TotalMilliseconds;
        }

        _logger.LogInformation($"END   | {controller}/{action} | Success={success} | {durationMs:0.##}ms | {endedAtUtc:O}");
    }
}
