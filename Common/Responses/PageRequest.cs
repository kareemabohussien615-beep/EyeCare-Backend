using System.ComponentModel.DataAnnotations;

namespace EyeCare.Api.Common.Responses;

/// <summary>Base for the query string of every paged list.</summary>
public class PageRequest
{
    [Range(1, 100_000, ErrorMessage = "Page must be between 1 and 100000")]
    public int Page { get; init; } = 1;

    [Range(1, 50, ErrorMessage = "Page size must be between 1 and 50")]
    public int PageSize { get; init; } = 10;
}
