namespace PokemonShortLink.Services.Models
{
    public class ResourceListRequest
    {
        public string? Keyword { get; set; }
        public string? OwnerId { get; set; }
        public bool? IsActive { get; set; }
        
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public bool IsDescending { get; set; } = true;
    }
}
