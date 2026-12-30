using Ardalis.Result;
using FastEndpoints;
using UgandaGeoDataApi.Features.Uganda.Services;
using UgandaGeoDataApi.Features.Uganda.ViewModels;

namespace UgandaGeoDataApi.Features.Uganda.Endpoints;

public class GetSubCountiesEndpoint(LocationHierarchyService locations)
    : Endpoint<SubCountySearchRequest, PagedResult<IReadOnlyList<SubCountyViewModel>>>
{
    public override void Configure()
    {
        Get("/api/subcounties");
        AllowAnonymous();
        Description(b => b
            .WithSummary("List or search subcounties")
            .WithDescription("Returns a page of subcounties, each with the names of its county and district. Filter by name to search.")
            .ProducesProblemDetails(400, "application/json+problem")
            .ProducesProblemFE<InternalErrorResponse>(500));
        Options(x => x.WithTags("SubCounties"));
        Summary(s =>
        {
            s.Params["name"] = "Part of the subcounty name. Not case sensitive. Leave empty for all subcounties.";
            s.Params["page"] = "Page number, starting at 1. Defaults to 1.";
            s.Params["pageSize"] = "Items per page, from 1 to 500. Defaults to 50.";
            s.Responses[200] = "A page of subcounties with paging totals. Empty if nothing matches.";
            s.Responses[400] = "The page or page size is not valid.";
            s.Responses[500] = "Something went wrong on the server.";
        });
    }

    public override async Task HandleAsync(SubCountySearchRequest req, CancellationToken ct)
    {
        var result = await locations.GetSubCountiesAsync(req, ct);

        await SendAsync(result, cancellation: ct);
    }
}
