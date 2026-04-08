namespace PokemonShortLink.Services.Models
{
    public class OwnerContext
    {
        public string OwnerId { get; set; } = string.Empty;
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
