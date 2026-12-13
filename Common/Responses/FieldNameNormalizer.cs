namespace EyeCare.Api.Common.Responses;

/// <summary>
/// Normalizes model-state keys and FluentValidation property names to the same
/// camelCase field convention used by the API contract.
/// </summary>
internal static class FieldNameNormalizer
{
    public static string Normalize(string? key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return string.Empty;
        }

        // JSON deserialization errors use JSON paths such as "$" or "$.email".
        var field = key.StartsWith("$.", StringComparison.Ordinal) ? key[2..] : key;

        if (field is "$" or "")
        {
            return string.Empty;
        }

        return string.Join(
            '.',
            field
                .Split('.', StringSplitOptions.RemoveEmptyEntries)
                .Select(segment => segment.Length == 0
                    ? segment
                    : char.ToLowerInvariant(segment[0]) + segment[1..]));
    }
}
