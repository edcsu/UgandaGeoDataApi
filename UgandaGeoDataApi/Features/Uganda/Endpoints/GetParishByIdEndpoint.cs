using FastEndpoints;
using UgandaGeoDataApi.Features.Uganda.Services;
using UgandaGeoDataApi.Features.Uganda.ViewModels;

namespace UgandaGeoDataApi.Features.Uganda.Endpoints;

public class GetParishByIdEndpoint(LocationHierarchyService locations)
    : Endpoint<LocationByIdRequest, ParishDetail>
{
    public override void Configure()
    {
        Get("/api/parishes/{id}");
        AllowAnonymous();
        Description(b => b
            .WithSummary("Get one parish")
            .WithDescription("Returns the parish with the names of its subcounty, county and district, plus all of its villages.")
            .ProducesProblemDetails(400, "application/json+problem")
            .ProducesProblemDetails(404, "application/json+problem")
            .ProducesProblemFE<InternalErrorResponse>(500));
        Options(x => x.WithTags("Parishes"));
        Summary(s =>
        {
            s.Params["id"] = "The parish ID.";
            s.Responses[200] = "The parish was found.";
            s.Responses[404] = "No parish has this ID.";
            s.Responses[500] = "Something went wrong on the server.";
        });
    }

    public override async Task HandleAsync(LocationByIdRequest req, CancellationToken ct)
    {
        var parish = await locations.GetParishAsync(req.Id, ct);

        if (parish is null)
        {
            await SendNotFoundAsync(ct);
            return;
        }

        await SendAsync(parish, cancellation: ct);
    }
}
