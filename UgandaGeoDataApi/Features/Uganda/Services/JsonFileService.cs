using System.Text.Json;
using UgandaGeoDataApi.Features.Uganda.Models;
using UgandaGeoDataApi.Features.Uganda.ViewModels;
using ZiggyCreatures.Caching.Fusion;

namespace UgandaGeoDataApi.Features.Uganda.Services;

public class JsonFileService(IWebHostEnvironment webHostEnvironment, IFusionCache cache)
{
    private const string DistrictsCacheKey = "locations:districts";
    private const string CountiesCacheKey = "locations:counties";
    private const string SubCountiesCacheKey = "locations:subcounties";
    private const string ParishesCacheKey = "locations:parishes";
    private const string VillagesCacheKey = "locations:villages";

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<IEnumerable<District>> GetDistrictsAsync(DistrictSearchRequest request, CancellationToken cancellationToken)
    {
        var districts = await LoadAsync<District>(DistrictsCacheKey, "districts.json", cancellationToken);

        return string.IsNullOrWhiteSpace(request.Name)
            ? districts
            : districts.Where(it => it.Name.Contains(request.Name, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<IEnumerable<County>> GetCountiesAsync(CountySearchRequest request, CancellationToken cancellationToken)
    {
        var counties = await LoadAsync<County>(CountiesCacheKey, "counties.json", cancellationToken);

        return string.IsNullOrWhiteSpace(request.Name)
            ? counties
            : counties.Where(it => it.Name.Contains(request.Name, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<IEnumerable<SubCounty>> GetSubCountiesAsync(SubCountySearchRequest request, CancellationToken cancellationToken)
    {
        var subCounties = await LoadAsync<SubCounty>(SubCountiesCacheKey, "subcounties.json", cancellationToken);

        return string.IsNullOrWhiteSpace(request.Name)
            ? subCounties
            : subCounties.Where(it => it.Name.Contains(request.Name, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<IEnumerable<Parish>> GetParishesAsync(ParishSearchRequest request, CancellationToken cancellationToken)
    {
        var parishes = await LoadAsync<Parish>(ParishesCacheKey, "parishes.json", cancellationToken);

        return string.IsNullOrWhiteSpace(request.Name)
            ? parishes
            : parishes.Where(it => it.Name.Contains(request.Name, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<IEnumerable<Village>> GetVillagesAsync(VillageSearchRequest request, CancellationToken cancellationToken)
    {
        var villages = await LoadAsync<Village>(VillagesCacheKey, "villages.json", cancellationToken);

        return string.IsNullOrWhiteSpace(request.Name)
            ? villages
            : villages.Where(it => it.Name.Contains(request.Name, StringComparison.OrdinalIgnoreCase));
    }

    private ValueTask<IReadOnlyList<T>> LoadAsync<T>(string cacheKey, string fileName, CancellationToken cancellationToken) =>
        cache.GetOrSetAsync<IReadOnlyList<T>>(
            cacheKey,
            async token =>
            {
                var path = Path.Combine(webHostEnvironment.ContentRootPath, "Features", "Uganda", "Repositories", fileName);
                await using var stream = File.OpenRead(path);

                return await JsonSerializer.DeserializeAsync<List<T>>(stream, Options, token) ?? [];
            },
            token: cancellationToken);
}
