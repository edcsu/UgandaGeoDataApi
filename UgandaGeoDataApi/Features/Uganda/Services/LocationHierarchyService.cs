using Ardalis.Result;
using UgandaGeoDataApi.Features.Uganda.Models;
using UgandaGeoDataApi.Features.Uganda.ViewModels;

namespace UgandaGeoDataApi.Features.Uganda.Services;

public class LocationHierarchyService(JsonFileService files)
{
    public async Task<PagedResult<IReadOnlyList<DistrictViewModel>>> GetDistrictsAsync(DistrictSearchRequest request, CancellationToken cancellationToken)
    {
        var districts = await files.GetDistrictsAsync(request, cancellationToken);

        var page = districts.ToPagedResult(request.Page, request.PageSize);
        var viewModels = page.Value
            .Select(it => new DistrictViewModel { Id = it.Id, Name = it.Name, Link = Link(it).Link })
            .ToList();

        return new PagedResult<IReadOnlyList<DistrictViewModel>>(page.PagedInfo, viewModels);
    }

    public async Task<PagedResult<IReadOnlyList<CountyViewModel>>> GetCountiesAsync(CountySearchRequest request, CancellationToken cancellationToken)
    {
        var counties = await files.GetCountiesAsync(request, cancellationToken);
        var parentsOf = await ParentsByDistrictIdAsync(cancellationToken);

        var page = counties.ToPagedResult(request.Page, request.PageSize);
        var viewModels = page.Value
            .Select(it => new CountyViewModel
            {
                Id = it.Id,
                Name = it.Name,
                District = it.District,
                Link = Link(it).Link,
                Parents = parentsOf[it.District]
            })
            .ToList();

        return new PagedResult<IReadOnlyList<CountyViewModel>>(page.PagedInfo, viewModels);
    }

    public async Task<PagedResult<IReadOnlyList<SubCountyViewModel>>> GetSubCountiesAsync(SubCountySearchRequest request, CancellationToken cancellationToken)
    {
        var subCounties = await files.GetSubCountiesAsync(request, cancellationToken);
        var parentsOf = await ParentsByCountyIdAsync(cancellationToken);

        var page = subCounties.ToPagedResult(request.Page, request.PageSize);
        var viewModels = page.Value
            .Select(it => new SubCountyViewModel
            {
                Id = it.Id,
                Name = it.Name,
                County = it.County,
                Link = Link(it).Link,
                Parents = parentsOf[it.County]
            })
            .ToList();

        return new PagedResult<IReadOnlyList<SubCountyViewModel>>(page.PagedInfo, viewModels);
    }

    public async Task<PagedResult<IReadOnlyList<ParishViewModel>>> GetParishesAsync(ParishSearchRequest request, CancellationToken cancellationToken)
    {
        var parishes = await files.GetParishesAsync(request, cancellationToken);
        var parentsOf = await ParentsBySubCountyIdAsync(cancellationToken);

        var page = parishes.ToPagedResult(request.Page, request.PageSize);
        var viewModels = page.Value
            .Select(it => new ParishViewModel
            {
                Id = it.Id,
                Name = it.Name,
                Subcounty = it.Subcounty,
                Link = Link(it).Link,
                Parents = parentsOf[it.Subcounty]
            })
            .ToList();

        return new PagedResult<IReadOnlyList<ParishViewModel>>(page.PagedInfo, viewModels);
    }

    public async Task<PagedResult<IReadOnlyList<VillageViewModel>>> GetVillagesAsync(VillageSearchRequest request, CancellationToken cancellationToken)
    {
        var villages = await files.GetVillagesAsync(request, cancellationToken);
        var parentsOf = await ParentsByParishIdAsync(cancellationToken);

        var page = villages.ToPagedResult(request.Page, request.PageSize);
        var viewModels = page.Value
            .Select(it => new VillageViewModel
            {
                Id = it.Id,
                Name = it.Name,
                Parish = it.Parish,
                Link = Link(it).Link,
                Parents = parentsOf[it.Parish]
            })
            .ToList();

        return new PagedResult<IReadOnlyList<VillageViewModel>>(page.PagedInfo, viewModels);
    }

    public async Task<DistrictDetail?> GetDistrictAsync(string id, CancellationToken cancellationToken)
    {
        var districts = await files.GetDistrictsAsync(new DistrictSearchRequest(), cancellationToken);
        var district = districts.FirstOrDefault(it => it.Id == id);

        if (district is null)
        {
            return null;
        }

        var countiesOf = await CountyNodesByDistrictIdAsync(cancellationToken);

        return new DistrictDetail(district.Id, district.Name, Link(district).Link, countiesOf(district.Id));
    }

    public async Task<CountyDetail?> GetCountyAsync(string id, CancellationToken cancellationToken)
    {
        var counties = await files.GetCountiesAsync(new CountySearchRequest(), cancellationToken);
        var county = counties.FirstOrDefault(it => it.Id == id);

        if (county is null)
        {
            return null;
        }

        var parentsOf = await ParentsByDistrictIdAsync(cancellationToken);
        var subCountiesOf = await SubCountyNodesByCountyIdAsync(cancellationToken);

        return new CountyDetail(county.Id, county.Name, Link(county).Link, parentsOf[county.District], subCountiesOf(county.Id));
    }

    public async Task<SubCountyDetail?> GetSubCountyAsync(string id, CancellationToken cancellationToken)
    {
        var subCounties = await files.GetSubCountiesAsync(new SubCountySearchRequest(), cancellationToken);
        var subCounty = subCounties.FirstOrDefault(it => it.Id == id);

        if (subCounty is null)
        {
            return null;
        }

        var parentsOf = await ParentsByCountyIdAsync(cancellationToken);
        var parishesOf = await ParishNodesBySubCountyIdAsync(cancellationToken);

        return new SubCountyDetail(subCounty.Id, subCounty.Name, Link(subCounty).Link, parentsOf[subCounty.County], parishesOf(subCounty.Id));
    }

    public async Task<ParishDetail?> GetParishAsync(string id, CancellationToken cancellationToken)
    {
        var parishes = await files.GetParishesAsync(new ParishSearchRequest(), cancellationToken);
        var parish = parishes.FirstOrDefault(it => it.Id == id);

        if (parish is null)
        {
            return null;
        }

        var parentsOf = await ParentsBySubCountyIdAsync(cancellationToken);
        var villagesOf = await VillageLinksByParishIdAsync(cancellationToken);

        return new ParishDetail(parish.Id, parish.Name, Link(parish).Link, parentsOf[parish.Subcounty], villagesOf(parish.Id));
    }

    public async Task<VillageDetail?> GetVillageAsync(string id, CancellationToken cancellationToken)
    {
        var villages = await files.GetVillagesAsync(new VillageSearchRequest(), cancellationToken);
        var village = villages.FirstOrDefault(it => it.Id == id);

        if (village is null)
        {
            return null;
        }

        var parentsOf = await ParentsByParishIdAsync(cancellationToken);

        return new VillageDetail(village.Id, village.Name, Link(village).Link, parentsOf[village.Parish]);
    }

    private async Task<Dictionary<string, Parents>> ParentsByDistrictIdAsync(CancellationToken cancellationToken)
    {
        var districts = await files.GetDistrictsAsync(new DistrictSearchRequest(), cancellationToken);

        return districts.ToDictionary(it => it.Id, it => new Parents { District = Link(it) });
    }

    private async Task<Dictionary<string, Parents>> ParentsByCountyIdAsync(CancellationToken cancellationToken)
    {
        var above = await ParentsByDistrictIdAsync(cancellationToken);
        var counties = await files.GetCountiesAsync(new CountySearchRequest(), cancellationToken);

        return counties.ToDictionary(it => it.Id, it => above[it.District] with { County = Link(it) });
    }

    private async Task<Dictionary<string, Parents>> ParentsBySubCountyIdAsync(CancellationToken cancellationToken)
    {
        var above = await ParentsByCountyIdAsync(cancellationToken);
        var subCounties = await files.GetSubCountiesAsync(new SubCountySearchRequest(), cancellationToken);

        return subCounties.ToDictionary(it => it.Id, it => above[it.County] with { Subcounty = Link(it) });
    }

    private async Task<Dictionary<string, Parents>> ParentsByParishIdAsync(CancellationToken cancellationToken)
    {
        var above = await ParentsBySubCountyIdAsync(cancellationToken);
        var parishes = await files.GetParishesAsync(new ParishSearchRequest(), cancellationToken);

        return parishes.ToDictionary(it => it.Id, it => above[it.Subcounty] with { Parish = Link(it) });
    }

    private async Task<Func<string, IReadOnlyList<LocationLink>>> VillageLinksByParishIdAsync(CancellationToken cancellationToken)
    {
        var villages = await files.GetVillagesAsync(new VillageSearchRequest(), cancellationToken);
        var byParish = villages.ToLookup(it => it.Parish);

        return parishId => byParish[parishId].Select(Link).ToList();
    }

    private async Task<Func<string, IReadOnlyList<ParishNode>>> ParishNodesBySubCountyIdAsync(CancellationToken cancellationToken)
    {
        var villagesOf = await VillageLinksByParishIdAsync(cancellationToken);
        var parishes = await files.GetParishesAsync(new ParishSearchRequest(), cancellationToken);
        var bySubCounty = parishes.ToLookup(it => it.Subcounty);

        return subCountyId => bySubCounty[subCountyId]
            .Select(it => new ParishNode(it.Id, it.Name, Link(it).Link, villagesOf(it.Id)))
            .ToList();
    }

    private async Task<Func<string, IReadOnlyList<SubCountyNode>>> SubCountyNodesByCountyIdAsync(CancellationToken cancellationToken)
    {
        var parishesOf = await ParishNodesBySubCountyIdAsync(cancellationToken);
        var subCounties = await files.GetSubCountiesAsync(new SubCountySearchRequest(), cancellationToken);
        var byCounty = subCounties.ToLookup(it => it.County);

        return countyId => byCounty[countyId]
            .Select(it => new SubCountyNode(it.Id, it.Name, Link(it).Link, parishesOf(it.Id)))
            .ToList();
    }

    private async Task<Func<string, IReadOnlyList<CountyNode>>> CountyNodesByDistrictIdAsync(CancellationToken cancellationToken)
    {
        var subCountiesOf = await SubCountyNodesByCountyIdAsync(cancellationToken);
        var counties = await files.GetCountiesAsync(new CountySearchRequest(), cancellationToken);
        var byDistrict = counties.ToLookup(it => it.District);

        return districtId => byDistrict[districtId]
            .Select(it => new CountyNode(it.Id, it.Name, Link(it).Link, subCountiesOf(it.Id)))
            .ToList();
    }

    private static LocationLink Link(District district) => new(district.Id, district.Name, $"/api/v1/districts/{district.Id}");

    private static LocationLink Link(County county) => new(county.Id, county.Name, $"/api/v1/counties/{county.Id}");

    private static LocationLink Link(SubCounty subCounty) => new(subCounty.Id, subCounty.Name, $"/api/v1/subcounties/{subCounty.Id}");

    private static LocationLink Link(Parish parish) => new(parish.Id, parish.Name, $"/api/v1/parishes/{parish.Id}");

    private static LocationLink Link(Village village) => new(village.Id, village.Name, $"/api/v1/villages/{village.Id}");
}
