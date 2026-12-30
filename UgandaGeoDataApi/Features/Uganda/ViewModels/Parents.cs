using System.Text.Json.Serialization;

namespace UgandaGeoDataApi.Features.Uganda.ViewModels;

public record Parents
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public LocationLink? Parish { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public LocationLink? Subcounty { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public LocationLink? County { get; init; }

    public required LocationLink District { get; init; }
}
