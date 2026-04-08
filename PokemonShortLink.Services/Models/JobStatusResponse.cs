namespace PokemonShortLink.Services.Models
{
    public class JobStatusResponse
    {
        public Guid JobId { get; set; }
        public JobStatus Status { get; set; }
        public string PokemonName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string? ShortCode { get; set; }
        public string? ShortLink { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
