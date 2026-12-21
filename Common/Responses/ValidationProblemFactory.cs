using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace EyeCare.Api.Common.Responses;

/// <summary>
/// Converts model-binding and JSON deserialization failures into the unified VALIDATION_ERROR shape.
/// </summary>
public static class ValidationProblemFactory
{
    private const string EmptyBodyMessage = "A non-empty request body is required.";
    private const string MalformedJsonMessage = "Malformed JSON in request body.";

    public static IActionResult Create(ActionContext context)
    {
        var parameterNames = context.ActionDescriptor.Parameters
            .Select(parameter => parameter.Name)
            .ToHashSet(StringComparer.Ordinal);

        var hasJsonBodyError = context.ModelState.Any(entry =>
            entry.Value is { Errors.Count: > 0 } &&
            (entry.Key == "$" ||
             entry.Key.StartsWith("$.", StringComparison.Ordinal) ||
             entry.Value.Errors.Any(error => error.ErrorMessage == EmptyBodyMessage)));

        var errors = new List<ApiError>();

        foreach (var entry in context.ModelState)
        {
            if (entry.Value is not { Errors.Count: > 0 })
            {
                continue;
            }

            // When JSON binding fails, MVC also adds "The <parameter> field is required."
            // for the body parameter. That is redundant with the actual body error.
            if (hasJsonBodyError &&
                parameterNames.Contains(entry.Key) &&
                entry.Value.Errors.All(error => IsRequiredParameterError(error, entry.Key)))
            {
                continue;
            }

            var field = NormalizeFieldName(entry.Key);
            foreach (var error in entry.Value.Errors)
            {
                var message = error.ErrorMessage ?? string.Empty;

                if (IsMalformedJson(message))
                {
                    errors.Add(new ApiError("body", MalformedJsonMessage));
                }
                else
                {
                    errors.Add(new ApiError(field, GetMessage(error, message, field)));
                }
            }
        }

        var response = ApiResponse<object>.Fail("VALIDATION_ERROR", "Validation failed", errors);
        return new BadRequestObjectResult(response);
    }

    private static bool IsRequiredParameterError(ModelError error, string parameterName) =>
        string.Equals(error.ErrorMessage, $"The {parameterName} field is required.", StringComparison.Ordinal);

    private static bool IsMalformedJson(string message) =>
        message.Contains("invalid start of a value", StringComparison.OrdinalIgnoreCase) ||
        message.Contains("invalid start of a property name", StringComparison.OrdinalIgnoreCase) ||
        message.Contains("is invalid after a value", StringComparison.OrdinalIgnoreCase) ||
        message.Contains("Expected a", StringComparison.OrdinalIgnoreCase) ||
        message.Contains("Expected depth", StringComparison.OrdinalIgnoreCase) ||
        message.Contains("Unterminated string", StringComparison.OrdinalIgnoreCase) ||
        message.Contains("The input does not contain any JSON tokens", StringComparison.OrdinalIgnoreCase) ||
        (message.Contains("Path: $", StringComparison.Ordinal) &&
         message.Contains("LineNumber:", StringComparison.Ordinal) &&
         !message.Contains("could not be converted", StringComparison.OrdinalIgnoreCase));

    private static string GetMessage(ModelError error, string message, string field)
    {
        if (error.Exception is JsonException ||
            message.Contains("JSON value could not be converted", StringComparison.OrdinalIgnoreCase) ||
            (message.Contains("could not be converted to", StringComparison.OrdinalIgnoreCase) &&
             message.Contains("Path: $", StringComparison.Ordinal)))
        {
            return field == "body"
                ? "The request body is not valid."
                : "The value is not valid for this field.";
        }

        return string.IsNullOrWhiteSpace(message)
            ? "The value is invalid."
            : message;
    }

    private static string NormalizeFieldName(string key)
    {
        if (string.IsNullOrWhiteSpace(key) || key == "$")
        {
            return "body";
        }

        var field = key;
        if (field.StartsWith("$.", StringComparison.Ordinal))
        {
            field = field[2..];
        }
        else if (field.StartsWith('$'))
        {
            field = field[1..];
        }

        field = field.TrimStart('.');
        if (field.Length == 0)
        {
            return "body";
        }

        var segments = field.Split('.');
        for (var i = 0; i < segments.Length; i++)
        {
            var segment = segments[i];
            if (segment.Length > 0 && char.IsUpper(segment[0]))
            {
                segments[i] = char.ToLowerInvariant(segment[0]) + segment[1..];
            }
        }

        return string.Join('.', segments);
    }
}
