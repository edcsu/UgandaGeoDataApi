using FastEndpoints;

namespace UgandaGeoDataApi.Features.Uganda.ViewModels;

public record PagedRequest
{
    [QueryParam]
    public string? Name { get; init; }

    [QueryParam]
    public int Page { get; init; } = 1;

    [QueryParam]
    public int PageSize { get; init; } = 50;
}
