namespace EyeCare.Api.Common.Responses;

/// <summary>
/// A single field-level error inside the unified API envelope.
/// </summary>
public sealed record ApiError(string Field, string Message);
