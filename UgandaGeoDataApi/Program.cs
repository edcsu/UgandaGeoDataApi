using FastEndpoints;
using FastEndpoints.OpenApi;
using Scalar.AspNetCore;
using UgandaGeoDataApi.Features.Uganda.Services;
using UgandaGeoDataApi.Infrastructure;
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
        o.MaxEndpointVersion = 1;
        o.AutoTagPathSegmentIndex = 0;
    });

builder.Services
    .AddFusionCache()
    .WithDefaultEntryOptions(o => o.Duration = TimeSpan.FromDays(7));

builder.Services.AddScoped<JsonFileService>();
builder.Services.AddScoped<LocationHierarchyService>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddApiRateLimiting(builder.Configuration);

builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .AllowAnyOrigin()
    .WithMethods("GET")
    .WithExposedHeaders("Retry-After")));

builder.Services
    .AddSecurityHeaderPolicies()
    .SetDefaultPolicy(p => p
        .AddDefaultApiSecurityHeaders()
        .AddCrossOriginResourcePolicy(x => x.CrossOrigin()))
    .AddPolicy("Docs", p => p.AddDefaultSecurityHeaders());

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseRouting();
app.UseCors();
app.UseSecurityHeaders();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseHttpsRedirection();
app.UseRateLimiter();

app.UseFastEndpoints(c =>
{
    c.Endpoints.RoutePrefix = "api";
    c.Versioning.Prefix = "v";
    c.Versioning.DefaultVersion = 1;
    c.Versioning.PrependToRoute = true;
    c.Errors.UseProblemDetails();
    c.Endpoints.Configurator = endpoint =>
    {
        endpoint.Description(b => b.ProducesProblemDetails(429, "application/problem+json"));
    };
});

app.MapOpenApi();
app.MapScalarApiReference("/docs").WithSecurityHeadersPolicy("Docs");

app.Run();