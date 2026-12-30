using Ardalis.Result;
using UgandaGeoDataApi.Features.Uganda.ViewModels;

namespace UgandaGeoDataApi.Features.Uganda.Services;

public static class PagingExtensions
{
    public static Page<T> ToPage<T>(this IEnumerable<T> source, int page, int pageSize)
    {
        var all = source as IReadOnlyCollection<T> ?? source.ToList();
        var skip = (page - 1L) * pageSize;
        IReadOnlyList<T> items = skip < all.Count ? all.Skip((int)skip).Take(pageSize).ToList() : [];
        var totalPages = (all.Count + pageSize - 1L) / pageSize;

        return new Page<T>(new PagedInfo(page, pageSize, totalPages, all.Count), items);
    }
}
