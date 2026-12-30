# Uganda GeoData API

A read-only API for Uganda's districts, counties, subcounties, parishes and villages.

## Run it

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project UgandaGeoDataApi
```

Then open the API docs at <http://localhost:5267/docs>. The OpenAPI file is at `/openapi/v1.json`.

With Docker, from the repo root:

```bash
docker build -f UgandaGeoDataApi/Dockerfile -t uganda-geodata-api .
docker run -p 8080:8080 uganda-geodata-api
```

## Endpoints

All endpoints are `GET` and need no login.

| List or search | Get one |
|---|---|
| `/api/v1/districts` | `/api/v1/districts/{id}` |
| `/api/v1/counties` | `/api/v1/counties/{id}` |
| `/api/v1/subcounties` | `/api/v1/subcounties/{id}` |
| `/api/v1/parishes` | `/api/v1/parishes/{id}` |
| `/api/v1/villages` | `/api/v1/villages/{id}` |

The list endpoints take these query parameters:

| Parameter | Meaning |
|---|---|
| `name` | Part of a name. Not case sensitive. |
| `page` | Page number, starting at 1. Defaults to 1. |
| `pageSize` | Items per page, from 1 to 500. Defaults to 50. |

```bash
curl "http://localhost:5267/api/v1/districts?name=abim&pageSize=10"
```

## Errors

Errors come back as [Problem Details](https://www.rfc-editor.org/rfc/rfc9457):

| Status | When |
|---|---|
| 400 | A query parameter is not valid. |
| 404 | Nothing has that ID. |
| 429 | Too many requests. Wait for the time in the `Retry-After` header. |
| 500 | Something went wrong on the server. |

## Rate limit

Each IP address gets 60 requests per minute on each endpoint. Change it in `appsettings.json`:

```json
"RateLimiting": {
  "HitLimit": 60,
  "DurationSeconds": 60
}
```

Or use the environment variables `RateLimiting__HitLimit` and `RateLimiting__DurationSeconds`.

Two things to know before you deploy:

- The Docker image reads the `X-Forwarded-*` headers, so limits apply to the address your proxy reports. It trusts any proxy, so don't expose the container straight to the internet. Outside Docker, set `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`.
- Each server instance counts requests on its own.

## Browser access and security

Any website can call the API from a browser (CORS allows `GET` from any origin, without credentials). Responses include security headers from [NetEscapades.AspNetCore.SecurityHeaders](https://github.com/andrewlock/NetEscapades.AspNetCore.SecurityHeaders).

## Built with

ASP.NET Core 10, [FastEndpoints](https://fast-endpoints.com), [Scalar](https://scalar.com) and [FusionCache](https://github.com/ZiggyCreatures/FusionCache). The data is read from JSON files in `UgandaGeoDataApi/Features/Uganda/Repositories` and cached in memory.
