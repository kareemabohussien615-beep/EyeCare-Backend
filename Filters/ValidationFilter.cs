using EyeCare.Api.Common.Responses;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EyeCare.Api.Filters;

/// <summary>
/// Validates each action argument that has a registered <see cref="IValidator{T}"/>.
/// Failing requests are short-circuited with the unified 400 VALIDATION_ERROR envelope;
/// no exception is thrown.
/// </summary>
public sealed class ValidationFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var errors = new List<ApiError>();
        var services = context.HttpContext.RequestServices;

        foreach (var argument in context.ActionArguments.Values)
        {
            if (argument is null)
            {
                continue;
            }

            var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
            if (services.GetService(validatorType) is not IValidator validator)
            {
                continue;
            }

            var validationContext = new ValidationContext<object>(argument);
            var result = await validator.ValidateAsync(validationContext, context.HttpContext.RequestAborted);

            if (result.IsValid)
            {
                continue;
            }

            errors.AddRange(result.Errors.Select(failure => new ApiError(
                FieldNameNormalizer.Normalize(failure.PropertyName),
                failure.ErrorMessage)));
        }

        if (errors.Count > 0)
        {
            var response = ApiResponse<object>.Fail("VALIDATION_ERROR", "Validation failed", errors);
            context.Result = new BadRequestObjectResult(response);
            return;
        }

        await next();
    }
}
