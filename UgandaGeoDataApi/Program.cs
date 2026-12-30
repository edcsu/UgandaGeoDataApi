using System.Text.Json.Serialization;
using FastEndpoints;
using FastEndpoints.OpenApi;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using UgandaGeoDataApi.Features.Uganda;
using UgandaGeoDataApi.Features.Uganda.Services;
using UgandaGeoDataApi.Infrastructure;
using ZiggyCreatures.Caching.Fusion;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var rateLimit = builder.Configuration.GetSection("RateLimiting").Get<RateLimitOptions>() ?? new RateLimitOptions();

builder.Services
    .AddFastEndpoints()
    .OpenApiDocument(o =>
    {
        o.DocumentName = "v1";
        o.Title = "Uganda GeoData API";
        o.Version = "v1";
        o.MaxEndpointVersion = 1;
        o.AutoTagPathSegmentIndex = 0;
        o.ShortSchemaNames = true;
        o.TagDescriptions = ApiDocs.DescribeTags;
        o.ConfigureOpenApi = openApi => openApi.AddDocumentTransformer((document, _, _) =>
        {
            document.Info.Description = ApiDocs.Description(rateLimit);
            document.Info.Contact = new OpenApiContact
            {
                Name = "GitHub",
                Url = new Uri("https://github.com/edcsu/UgandaGeoDataApi")
            };

            return Task.CompletedTask;
        }).AddOperationTransformer((operation, _, _) =>
        {
            ApiDocs.AddQueryExamples(operation);

            return Task.CompletedTask;
        });
    });

// Show enums by name, not number. This one covers the OpenAPI document.
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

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
    c.Serializer.Options.Converters.Add(new JsonStringEnumConverter());
    c.Endpoints.Configurator = endpoint =>
    {
        endpoint.Description(b => b.ProducesProblemDetails(429, "application/problem+json"));
    };
});

app.MapOpenApi();
app.MapScalarApiReference("/docs").WithSecurityHeadersPolicy("Docs");

app.Run();