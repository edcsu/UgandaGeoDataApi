using FastEndpoints;
using FastEndpoints.Swagger;
using UgandaGeoDataApi.Features.Uganda.Services;
using UgandaGeoDataApi.Features.Uganda.Swagger;
using ZiggyCreatures.Caching.Fusion;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services
    .AddFastEndpoints()
    .SwaggerDocument(o =>
    {
        o.DocumentSettings = s =>
        {
            s.Title = "Uganda GeoData API";
            s.Version = "v1";
            s.OperationProcessors.Add(new EndpointTextProcessor());
        };
        o.AutoTagPathSegmentIndex = 0;
    });

builder.Services
    .AddFusionCache()
    .WithDefaultEntryOptions(o => o.Duration = TimeSpan.FromDays(7));

builder.Services.AddScoped<JsonFileService>();
builder.Services.AddScoped<LocationHierarchyService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
}

app.UseHttpsRedirection();

app.UseFastEndpoints()
    .UseSwaggerGen();

app.Run();