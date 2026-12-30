using FastEndpoints;
using UgandaGeoDataApi.Features.Uganda.Services;
using UgandaGeoDataApi.Features.Uganda.ViewModels;

namespace UgandaGeoDataApi.Features.Uganda.Endpoints;

public class GetCountyByIdEndpoint(LocationHierarchyService locations)
    : Endpoint<LocationByIdRequest, CountyDetail>
{
    public override void Configure()
    {
        Get("/counties/{id}");
        AllowAnonymous();
        Description(b => b
            .WithSummary("Get one county")
            .WithDescription("Returns the county with the name of its district, plus all of its subcounties, parishes and villages.")
            .ProducesProblemDetails(400, "application/json+problem")
            .ProducesProblemDetails(404, "application/json+problem")
            .ProducesProblemDetails(500, "application/problem+json"));
        Options(x => x.WithTags("Counties"));
        Summary(s =>
        {
            s.Params["id"] = "The county ID.";
            s.Responses[200] = "The county was found.";
            s.Responses[404] = "No county has this ID.";
            s.Responses[500] = "Something went wrong on the server.";
        });
    }

    public override async Task HandleAsync(LocationByIdRequest req, CancellationToken ct)
    {
        var county = await locations.GetCountyAsync(req.Id, ct);

        if (county is null)
        {
            await Send.ResultAsync(TypedResults.Problem(statusCode: StatusCodes.Status404NotFound));
            return;
        }

        await Send.OkAsync(county, ct);
    }
}
