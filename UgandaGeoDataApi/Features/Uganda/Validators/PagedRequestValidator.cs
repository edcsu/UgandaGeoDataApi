using FastEndpoints;
using FluentValidation;
using UgandaGeoDataApi.Features.Uganda.ViewModels;

namespace UgandaGeoDataApi.Features.Uganda.Validators;

public abstract class PagedRequestValidator<TRequest> : Validator<TRequest> where TRequest : PagedRequest
{
    private const int MaxPageSize = 500;

    protected PagedRequestValidator()
    {
        RuleFor(it => it.Page).GreaterThanOrEqualTo(1);
        RuleFor(it => it.PageSize).InclusiveBetween(1, MaxPageSize).WithName("Page Size");
    }
}

public class DistrictSearchRequestValidator : PagedRequestValidator<DistrictSearchRequest>;

public class CountySearchRequestValidator : PagedRequestValidator<CountySearchRequest>;

public class SubCountySearchRequestValidator : PagedRequestValidator<SubCountySearchRequest>;

public class ParishSearchRequestValidator : PagedRequestValidator<ParishSearchRequest>;

public class VillageSearchRequestValidator : PagedRequestValidator<VillageSearchRequest>;
