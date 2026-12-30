using FastEndpoints;

namespace UgandaGeoDataApi.Features.Uganda.ViewModels;

public record PagedRequest
{
    /// <example>"Abim"</example>
    [QueryParam]
    public string? Name { get; init; }

    /// <example>1</example>
    [QueryParam]
    public int Page { get; init; } = 1;

    /// <example>50</example>
    [QueryParam]
    public int PageSize { get; init; } = 50;
}
