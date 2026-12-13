namespace EyeCare.Api.Common.Responses;

/// <summary>
/// A single field-level error inside the unified API envelope.
/// </summary>
public sealed class ApiError
{
    public ApiError()
    {
    }

    public ApiError(string field, string message)
    {
        Field = field;
        Message = message;
    }

    public string Field { get; init; } = string.Empty;

    public string Message { get; init; } = string.Empty;
}
