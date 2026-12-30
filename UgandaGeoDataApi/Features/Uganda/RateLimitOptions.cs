namespace UgandaGeoDataApi.Features.Uganda;

public record RateLimitOptions
{
    public int HitLimit { get; init; } = 60;
    public int DurationSeconds { get; init; } = 60;
}
