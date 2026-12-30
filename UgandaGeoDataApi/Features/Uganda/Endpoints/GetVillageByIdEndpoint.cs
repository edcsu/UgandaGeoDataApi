using FastEndpoints;
using UgandaGeoDataApi.Features.Uganda.Services;
using UgandaGeoDataApi.Features.Uganda.ViewModels;

namespace UgandaGeoDataApi.Features.Uganda.Endpoints;

public class GetVillageByIdEndpoint(LocationHierarchyService locations)
    : Endpoint<LocationByIdRequest, VillageDetail>
{
    public override void Configure()
    {
        Get("/api/villages/{id}");
        AllowAnonymous();
        Description(b => b
            .WithSummary("Get one village")
            .WithDescription("Returns the village with the names of its parish, subcounty, county and district.")
            .ProducesProblemDetails(400, "application/json+problem")
            .ProducesProblemDetails(404, "application/json+problem")
            .ProducesProblemFE<InternalErrorResponse>(500));
        Options(x => x.WithTags("Villages"));
        Summary(s =>
        {
            s.Params["id"] = "The village ID.";
            s.Responses[200] = "The village was found.";
            s.Responses[404] = "No village has this ID.";
            s.Responses[500] = "Something went wrong on the server.";
        });
    }

    public override async Task HandleAsync(LocationByIdRequest req, CancellationToken ct)
    {
        var village = await locations.GetVillageAsync(req.Id, ct);

        if (village is null)
        {
            await SendNotFoundAsync(ct);
            return;
        }

        await SendAsync(village, cancellation: ct);
    }
}
