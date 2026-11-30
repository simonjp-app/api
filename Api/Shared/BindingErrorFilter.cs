using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Api.Shared;

/// <summary>
/// Returns 400 for malformed or missing request bodies, while leaving
/// DataAnnotations validation to the domain services (which return 422).
/// </summary>
public sealed class BindingErrorFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        var bodyParameter = context.ActionDescriptor.Parameters
            .FirstOrDefault(parameter => parameter.BindingInfo?.BindingSource == BindingSource.Body);

        var hasBindingError = bodyParameter is not null
            && context.ActionArguments.TryGetValue(bodyParameter.Name, out var body)
            && body is null;

        if (!hasBindingError)
        {
            hasBindingError = context.ModelState.Any(entry =>
                entry.Key.StartsWith('$') ||
                entry.Key is "" ||
                entry.Value?.Errors.Any(error => error.Exception is not null) == true);
        }

        if (hasBindingError)
        {
            context.Result = new BadRequestResult();
        }
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }
}
