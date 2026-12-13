using EyeCare.Api.Common.Responses;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EyeCare.Api.Filters;

/// <summary>
/// Runs the FluentValidation validator registered for each action argument and
/// short-circuits with the unified 400 VALIDATION_ERROR envelope when one fails.
/// Model-binding / JSON deserialization failures are still handled by
/// ApiBehaviorOptions.InvalidModelStateResponseFactory.
/// </summary>
public sealed class ValidationFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        foreach (var parameter in context.ActionDescriptor.Parameters)
        {
            if (!context.ActionArguments.TryGetValue(parameter.Name, out var argument) ||
                argument is null)
            {
                continue;
            }

            var modelType = parameter.ParameterType;
            var validatorType = typeof(IValidator<>).MakeGenericType(modelType);

            if (context.HttpContext.RequestServices.GetService(validatorType) is not IValidator validator)
            {
                continue;
            }

            var validationContextType = typeof(ValidationContext<>).MakeGenericType(modelType);
            var validationContext = (IValidationContext)Activator.CreateInstance(
                validationContextType,
                argument)!;

            var result = await validator.ValidateAsync(
                validationContext,
                context.HttpContext.RequestAborted);

            if (result.IsValid)
            {
                continue;
            }

            var errors = result.Errors
                .Select(failure => new ApiError
                {
                    Field = FieldNameNormalizer.Normalize(failure.PropertyName),
                    Message = failure.ErrorMessage
                })
                .ToList();

            context.Result = new BadRequestObjectResult(
                ApiResponse<object>.Fail("VALIDATION_ERROR", "Validation failed", errors));

            return;
        }

        await next();
    }
}
