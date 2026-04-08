namespace PokemonShortLink.Services.Extensions
{
    public static class PaginationExtensions
    {
        public static async Task<BasePaginatedList<T>> ToPagedListAsync<T>(
            this IQueryable<T> query,
            int pageIndex,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            var count = await query.CountAsync(cancellationToken);
            
            // Default safeguards
            if (pageIndex < 1) pageIndex = 1;
            if (pageSize < 1) pageSize = 10;

            var skip = (pageIndex - 1) * pageSize;
            var items = await query.Skip(skip).Take(pageSize).ToListAsync(cancellationToken);

            return new BasePaginatedList<T>(items, count, pageIndex, pageSize);
        }
    }
}
