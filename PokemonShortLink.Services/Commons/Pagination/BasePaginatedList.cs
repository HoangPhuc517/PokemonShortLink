namespace PokemonShortLink.Services.Commons.Pagination
{
    public class BasePaginatedList<T>
    {
        public List<T> Items { get; set; } = new List<T>();
        public int TotalItems { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }

        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;

        public BasePaginatedList() { }

        public BasePaginatedList(List<T> items, int count, int pageNumber, int pageSize)
        {
            TotalItems = count;
            CurrentPage = pageNumber > 0 ? pageNumber : 1;
            PageSize = pageSize > 0 ? pageSize : 10;
            TotalPages = (int)Math.Ceiling(count / (double)PageSize);
            Items = items;
        }
    }
}
