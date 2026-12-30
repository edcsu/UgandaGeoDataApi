namespace UgandaGeoDataApi.Features.Uganda.ViewModels;

public record LocationByIdRequest
{
    public string Id { get; init; } = default!;
}
