namespace UgandaGeoDataApi.Features.Uganda.ViewModels;

/// <summary>A short pointer to another location.</summary>
public record LocationLink(string Id, string Name, string Link)
{
    /// <summary>The location ID.</summary>
    /// <example>"98"</example>
    public string Id { get; init; } = Id;

    /// <summary>The location name.</summary>
    /// <example>"Abim"</example>
    public string Name { get; init; } = Name;

    /// <summary>Where to get the full record.</summary>
    /// <example>"/api/v1/districts/98"</example>
    public string Link { get; init; } = Link;
}
