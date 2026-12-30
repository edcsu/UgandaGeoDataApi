using FastEndpoints;
using UgandaGeoDataApi.Features.Uganda.Services;
using UgandaGeoDataApi.Features.Uganda.ViewModels;

namespace UgandaGeoDataApi.Features.Uganda.Endpoints;

public class GetDistrictByIdEndpoint(LocationHierarchyService locations)
    : Endpoint<LocationByIdRequest, DistrictDetail>
{
    public override void Configure()
    {
        Get("/districts/{id}");
        AllowAnonymous();
        Description(b => b
            .WithSummary("Get one district")
            .WithDescription("Returns the district with all of its counties, subcounties, parishes and villages.")
            .ProducesProblemDetails(400, "application/json+problem")
            .ProducesProblemDetails(404, "application/json+problem")
            .ProducesProblemDetails(500, "application/problem+json"));
        Options(x => x.WithTags("Districts"));
        Summary(s =>
        {
            s.Params["id"] = "The district ID.";
            s.Responses[200] = "The district was found.";
            s.Responses[404] = "No district has this ID.";
            s.Responses[500] = "Something went wrong on the server.";
        });
    }

    public override async Task HandleAsync(LocationByIdRequest req, CancellationToken ct)
    {
        var district = await locations.GetDistrictAsync(req.Id, ct);

        if (district is null)
        {
            await Send.ResultAsync(TypedResults.Problem(statusCode: StatusCodes.Status404NotFound));
            return;
        }

        await Send.OkAsync(district, ct);
    }
}
