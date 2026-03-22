using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Assignment_3.Filters;

// One place to catch unexpected controller errors, log them, and show a friendly message.
public sealed class GlobalExceptionFilter : IExceptionFilter
{
    private readonly ILogger<GlobalExceptionFilter> _logger;
    private readonly ITempDataDictionaryFactory _tempDataFactory;

    public GlobalExceptionFilter(
        ILogger<GlobalExceptionFilter> logger,
        ITempDataDictionaryFactory tempDataFactory)
    {
        _logger = logger;
        _tempDataFactory = tempDataFactory;
    }

    public void OnException(ExceptionContext context)
    {
        // Full exception (message + stack trace) goes to the logs.
        _logger.LogError(context.Exception, "Unhandled exception: {Message}", context.Exception.Message);

        // TempData survives a redirect, so the Error page can read and display the message.
        var tempData = _tempDataFactory.GetTempData(context.HttpContext);
        tempData["ErrorMessage"] = "Something went wrong while processing your request. Please try again later.";

        // Send the user to a clean error page instead of a yellow-screen-style crash.
        context.Result = new RedirectToActionResult("Error", "Home", null);
        context.ExceptionHandled = true;
    }
}
