namespace UgandaGeoDataApi.Features.Uganda.ViewModels;

public record LocationByIdRequest
{
    /// <example>"98"</example>
    public string Id { get; init; } = default!;
}
