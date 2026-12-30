using Ardalis.Result;
using FastEndpoints;
using UgandaGeoDataApi.Features.Uganda.Services;
using UgandaGeoDataApi.Features.Uganda.ViewModels;

namespace UgandaGeoDataApi.Features.Uganda.Endpoints;

public class GetParishesEndpoint(LocationHierarchyService locations)
    : Endpoint<ParishSearchRequest, PagedResult<IReadOnlyList<ParishViewModel>>>
{
    public override void Configure()
    {
        Get("/api/parishes");
        AllowAnonymous();
        Description(b => b
            .WithSummary("List or search parishes")
            .WithDescription("Returns a page of parishes, each with the names of its subcounty, county and district. Filter by name to search.")
            .ProducesProblemDetails(400, "application/json+problem")
            .ProducesProblemFE<InternalErrorResponse>(500));
        Options(x => x.WithTags("Parishes"));
        Summary(s =>
        {
            s.Params["name"] = "Part of the parish name. Not case sensitive. Leave empty for all parishes.";
            s.Params["page"] = "Page number, starting at 1. Defaults to 1.";
            s.Params["pageSize"] = "Items per page, from 1 to 500. Defaults to 50.";
            s.Responses[200] = "A page of parishes with paging totals. Empty if nothing matches.";
            s.Responses[400] = "The page or page size is not valid.";
            s.Responses[500] = "Something went wrong on the server.";
        });
    }

    public override async Task HandleAsync(ParishSearchRequest req, CancellationToken ct)
    {
        var result = await locations.GetParishesAsync(req, ct);

        await SendAsync(result, cancellation: ct);
    }
}
