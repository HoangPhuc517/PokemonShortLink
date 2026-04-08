namespace PokemonShortLink.Services.Models
{
    public class ShortLinkResponse
    {
        // Pokémon data
        public PokemonInfo? Pokemon { get; set; }
        // Owner Information
        public OwnerInfo? Owner { get; set; }
        // Metadata where request
        public RequestMetadata? Metadata { get; set; }
    }
    public class PokemonInfo
    {
        public string Name { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
    public class OwnerInfo
    {
        public string OwnerId { get; set; } = string.Empty;
    }
    public class RequestMetadata
    {
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
