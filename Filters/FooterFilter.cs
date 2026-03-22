using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Assignment_3.Filters;

// Adds a standard footer message to all Razor views so we don't copy/paste it everywhere.
public sealed class FooterFilter : IResultFilter
{
    private readonly ILogger<FooterFilter> _logger;

    public FooterFilter(ILogger<FooterFilter> logger)
    {
        _logger = logger;
    }

    public void OnResultExecuting(ResultExecutingContext context)
    {
        // Only set ViewData when we're actually rendering a view.
        if (context.Controller is Controller controller &&
            (context.Result is ViewResult or PartialViewResult))
        {
            controller.ViewData["FooterMessage"] = "Conestoga College - UCMS © 2026 – Confidential Academic System";
        }

        _logger.LogInformation("Result executing (about to render) at {Timestamp}", DateTimeOffset.Now);
    }

    public void OnResultExecuted(ResultExecutedContext context)
    {
        _logger.LogInformation("Result executed (finished rendering) at {Timestamp}", DateTimeOffset.Now);
    }
}
