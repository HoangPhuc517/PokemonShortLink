namespace PokemonShortLink.Services.Commons.Options
{
    public class PokeApiSettings
    {
        public const string SectionName = "PokeApiSettings";
        public string BaseAddress { get; set; } = "https://pokeapi.co/api/v2/";
        public string UserAgent { get; set; } = "PokemonShortLinkApp/1.0";
        public int TimeoutSeconds { get; set; } = 120;
        public int AttemptTimeoutSeconds { get; set; } = 30;
        public int TotalRequestTimeoutSeconds { get; set; } = 120;
        public int MaxRetryAttempts { get; set; } = 3;
        public int RetryDelaySeconds { get; set; } = 2;
        public int CircuitBreakerSamplingDurationSeconds { get; set; } = 60;
    }
}
