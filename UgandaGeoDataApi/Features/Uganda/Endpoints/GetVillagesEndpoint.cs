using Ardalis.Result;
using FastEndpoints;
using UgandaGeoDataApi.Features.Uganda.Services;
using UgandaGeoDataApi.Features.Uganda.ViewModels;

namespace UgandaGeoDataApi.Features.Uganda.Endpoints;

public class GetVillagesEndpoint(LocationHierarchyService locations)
    : Endpoint<VillageSearchRequest, PagedResult<IReadOnlyList<VillageViewModel>>>
{
    public override void Configure()
    {
        Get("/api/villages");
        AllowAnonymous();
        Description(b => b
            .WithSummary("List or search villages")
            .WithDescription("Returns a page of villages, each with the names of its parish, subcounty, county and district. Filter by name to search.")
            .ProducesProblemDetails(400, "application/json+problem")
            .ProducesProblemFE<InternalErrorResponse>(500));
        Options(x => x.WithTags("Villages"));
        Summary(s =>
        {
            s.Params["name"] = "Part of the village name. Not case sensitive. Leave empty for all villages.";
            s.Params["page"] = "Page number, starting at 1. Defaults to 1.";
            s.Params["pageSize"] = "Items per page, from 1 to 500. Defaults to 50.";
            s.Responses[200] = "A page of villages with paging totals. Empty if nothing matches.";
            s.Responses[400] = "The page or page size is not valid.";
            s.Responses[500] = "Something went wrong on the server.";
        });
    }

    public override async Task HandleAsync(VillageSearchRequest req, CancellationToken ct)
    {
        var result = await locations.GetVillagesAsync(req, ct);

        await SendAsync(result, cancellation: ct);
    }
}
