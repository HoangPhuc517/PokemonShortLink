namespace PokemonShortLink.Services.Models
{
    public class ResourceListResponse
    {
        public string PokemonName { get; set; } = string.Empty;
        public string ShortCode { get; set; } = string.Empty;
        public string ShortLink { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
