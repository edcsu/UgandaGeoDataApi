using FastEndpoints;
using FastEndpoints.OpenApi;
using Scalar.AspNetCore;
using UgandaGeoDataApi.Features.Uganda.Services;
using ZiggyCreatures.Caching.Fusion;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services
    .AddFastEndpoints()
    .OpenApiDocument(o =>
    {
        o.DocumentName = "v1";
        o.Title = "Uganda GeoData API";
        o.Version = "v1";
        o.AutoTagPathSegmentIndex = 0;
    });

builder.Services
    .AddFusionCache()
    .WithDefaultEntryOptions(o => o.Duration = TimeSpan.FromDays(7));

builder.Services.AddScoped<JsonFileService>();
builder.Services.AddScoped<LocationHierarchyService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseHttpsRedirection();

app.UseFastEndpoints();

app.MapOpenApi();
app.MapScalarApiReference("/docs");

app.Run();