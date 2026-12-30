using Ardalis.Result;

namespace UgandaGeoDataApi.Features.Uganda.ViewModels;

/// <summary>One page of results. A request that fails returns Problem Details instead.</summary>
public record Page<T>(PagedInfo PagedInfo, IReadOnlyList<T> Value)
{
    public ResultStatus Status { get; init; } = ResultStatus.Ok;

    public bool IsSuccess { get; init; } = true;

    public string SuccessMessage { get; init; } = string.Empty;

    public string CorrelationId { get; init; } = string.Empty;

    public string Location { get; init; } = string.Empty;

    public IEnumerable<string> Errors { get; init; } = [];

    public IEnumerable<ValidationError> ValidationErrors { get; init; } = [];
}
