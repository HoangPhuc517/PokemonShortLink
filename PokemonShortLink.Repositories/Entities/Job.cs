namespace PokemonShortLink.Repositories.Entities
{
    public class Job
    {
        public Guid Id { get; set; }
        public string PokemonName { get; set; } = string.Empty;
        public string OwnerId { get; set; } = string.Empty;
        public JobStatus Status { get; set; } = JobStatus.Pending;
        public string? ErrorMessage { get; set; }
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public PokemonResource? Resource { get; set; }
    }
}
