namespace EyeCare.Api.Common.Responses;

internal static class FieldNameNormalizer
{
    public static string Normalize(string? key)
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
