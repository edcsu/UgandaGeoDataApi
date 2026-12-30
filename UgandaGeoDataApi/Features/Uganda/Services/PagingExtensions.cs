using Ardalis.Result;

namespace UgandaGeoDataApi.Features.Uganda.Services;

public static class PagingExtensions
{
    public static PagedResult<IReadOnlyList<T>> ToPagedResult<T>(this IEnumerable<T> source, int page, int pageSize)
    {
        var all = source as IReadOnlyCollection<T> ?? source.ToList();
        var skip = (page - 1L) * pageSize;
        IReadOnlyList<T> items = skip < all.Count ? all.Skip((int)skip).Take(pageSize).ToList() : [];
        var totalPages = (all.Count + pageSize - 1L) / pageSize;

        return new PagedResult<IReadOnlyList<T>>(new PagedInfo(page, pageSize, totalPages, all.Count), items);
    }
}
