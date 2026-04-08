namespace PokemonShortLink.Services.Models
{
    public class CreatePokemonResponse
    {
        
        public bool IsExisting { get; set; }
        public Guid? JobId { get; set; }
        public JobStatus? Status { get; set; }
        public string? ShortCode { get; set; }
        public string? ShortLink { get; set; }
        public string? PokemonName { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public string? Message { get; set; }


        /// <summary>
        /// Create Response for new Job
        /// </summary>
        public static CreatePokemonResponse NewJob(Guid jobId)
        {
            return new CreatePokemonResponse
            {
                IsExisting = false,
                JobId = jobId,
                Status = JobStatus.Pending
            };
        }
        /// <summary>
        /// Create Response for existing Job and Resource Pokemon
        /// </summary>
        public static CreatePokemonResponse Existing(string shortCode, string pokemonName, DateTime expiresAt, string baseUrl)
        {
            return new CreatePokemonResponse
            {
                IsExisting = true,
                ShortCode = shortCode,
                ShortLink = $"{baseUrl}/s/{shortCode}",
                PokemonName = pokemonName,
                ExpiresAt = expiresAt,
                Message = "Resource already exists for this Pokémon"
            };
        }
    }
}
