using FastEndpoints;
using UgandaGeoDataApi.Features.Uganda.Services;
using UgandaGeoDataApi.Features.Uganda.ViewModels;

namespace UgandaGeoDataApi.Features.Uganda.Endpoints;

public class GetSubCountyByIdEndpoint(LocationHierarchyService locations)
    : Endpoint<LocationByIdRequest, SubCountyDetail>
{
    public override void Configure()
    {
        Get("/subcounties/{id}");
        AllowAnonymous();
        Description(b => b
            .WithSummary("Get one subcounty")
            .WithDescription("Returns the subcounty with the names of its county and district, plus all of its parishes and villages.")
            .ProducesProblemDetails(400, "application/json+problem")
            .ProducesProblemDetails(404, "application/json+problem")
            .ProducesProblemDetails(500, "application/problem+json"));
        Options(x => x.WithTags("SubCounties"));
        Summary(s =>
        {
            s.Params["id"] = "The subcounty ID.";
            s.Responses[200] = "The subcounty was found.";
            s.Responses[404] = "No subcounty has this ID.";
            s.Responses[500] = "Something went wrong on the server.";
        });
    }

    public override async Task HandleAsync(LocationByIdRequest req, CancellationToken ct)
    {
        var subCounty = await locations.GetSubCountyAsync(req.Id, ct);

        if (subCounty is null)
        {
            await Send.ResultAsync(TypedResults.Problem(statusCode: StatusCodes.Status404NotFound));
            return;
        }

        await Send.OkAsync(subCounty, ct);
    }
}
