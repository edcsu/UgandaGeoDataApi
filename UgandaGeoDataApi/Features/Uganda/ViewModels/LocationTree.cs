namespace UgandaGeoDataApi.Features.Uganda.ViewModels;

public record ParishNode(string Id, string Name, string Link, IReadOnlyList<LocationLink> Villages);

public record SubCountyNode(string Id, string Name, string Link, IReadOnlyList<ParishNode> Parishes);

public record CountyNode(string Id, string Name, string Link, IReadOnlyList<SubCountyNode> Subcounties);

public record DistrictDetail(string Id, string Name, string Link, IReadOnlyList<CountyNode> Counties);

public record CountyDetail(string Id, string Name, string Link, Parents Parents, IReadOnlyList<SubCountyNode> Subcounties);

public record SubCountyDetail(string Id, string Name, string Link, Parents Parents, IReadOnlyList<ParishNode> Parishes);

public record ParishDetail(string Id, string Name, string Link, Parents Parents, IReadOnlyList<LocationLink> Villages);

public record VillageDetail(string Id, string Name, string Link, Parents Parents);
