using System.Text.Json.Nodes;
using Microsoft.OpenApi;
using UgandaGeoDataApi.Features.Uganda;

namespace UgandaGeoDataApi.Infrastructure;

public static class ApiDocs
{
    public static void DescribeTags(Dictionary<string, string> tags)
    {
        tags["Districts"] = "The top level. Each district has counties.";
        tags["Counties"] = "Counties belong to a district.";
        tags["SubCounties"] = "Subcounties belong to a county.";
        tags["Parishes"] = "Parishes belong to a subcounty.";
        tags["Villages"] = "The smallest level. Villages belong to a parish.";
    }

    public static void AddQueryExamples(OpenApiOperation operation)
    {
        foreach (var parameter in operation.Parameters?.OfType<OpenApiParameter>() ?? [])
        {
            parameter.Example = parameter.Name switch
            {
                "name" => JsonValue.Create("Abim"),
                "page" => JsonValue.Create(1),
                "pageSize" => JsonValue.Create(50),
                _ => parameter.Example
            };
        }
    }

    public static string Description(RateLimitOptions rateLimit) => $$"""
        ## Introduction

        A read-only API for Uganda's administrative areas:

        District → County → Subcounty → Parish → Village

        You can list or search each level, or get one record by its ID.

        ## Base URL

        `https://ugandageodataapi.onrender.com`

        All endpoints start with `/api/v1`. The `v1` is the API version.

        ## Authentication

        None. You don't need a key or a login.

        ## Requests

        Every endpoint uses `GET`. There is no request body.

        ```bash
        curl "https://ugandageodataapi.onrender.com/api/v1/districts?name=abim"
        ```

        ## Responses

        Responses are JSON.

        - A list has `pagedInfo` (page number, page size and totals) and `value` (the records).
        - A single record includes its parents, its children, or both.

        ## Pagination and search

        | Parameter | Meaning |
        |---|---|
        | `name` | Part of a name. Not case sensitive. |
        | `page` | Page number, starting at 1. Defaults to 1. |
        | `pageSize` | Items per page, from 1 to 500. Defaults to 50. |

        ## Errors

        Errors come back as [Problem Details](https://www.rfc-editor.org/rfc/rfc9457).

        | Status | When |
        |---|---|
        | 400 | A query parameter is not valid. |
        | 404 | Nothing has that ID. |
        | 429 | Too many requests. |
        | 500 | Something went wrong on the server. |

        ```json
        {
          "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
          "title": "Not Found",
          "status": 404
        }
        ```

        ## Rate limiting

        Each IP address gets {{rateLimit.HitLimit}} requests every {{rateLimit.DurationSeconds}} seconds on each endpoint.
        If you go over, you get a 429. Wait for the number of seconds in the `Retry-After` header.

        ## Changelog

        No entries yet.
        """;
}
