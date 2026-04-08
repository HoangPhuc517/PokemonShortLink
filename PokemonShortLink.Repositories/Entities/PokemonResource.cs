namespace PokemonShortLink.Repositories.Entities
{
    public class PokemonResource
    {
        public Guid Id { get; set; }
        public Guid JobId { get; set; }
        public string ShortCode { get; set; } = string.Empty;
        public string OwnerId { get; set; } = string.Empty;
        public string PokemonName { get; set; } = string.Empty;
        public string PokemonImage { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public Job Job { get; set; } = null!;
    }
}
