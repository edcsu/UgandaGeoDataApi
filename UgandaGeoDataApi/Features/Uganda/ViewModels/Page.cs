using Ardalis.Result;

namespace UgandaGeoDataApi.Features.Uganda.ViewModels;

/// <summary>One page of results.</summary>
public record Page<T>(PagedInfo PagedInfo, IReadOnlyList<T> Value);
