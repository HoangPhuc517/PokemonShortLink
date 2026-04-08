using System.Text.Json.Serialization;

namespace PokemonShortLink.Services.Models
{
    public class PokeApiPokemonResponse
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
        [JsonPropertyName("sprites")]
        public PokeApiSprites Sprites { get; set; } = new();
    }
    public class PokeApiSprites
    {
        [JsonPropertyName("front_default")]
        public string? FrontDefault { get; set; }
    }
    /// <summary>
    /// Model cho response từ GET /api/v2/pokemon-species/{name}
    /// Chỉ cần flavor_text_entries để lấy mô tả
    /// </summary>
    public class PokeApiSpeciesResponse
    {
        [JsonPropertyName("flavor_text_entries")]
        public List<PokeApiFlavorText> FlavorTextEntries { get; set; } = new();
    }
    public class PokeApiFlavorText
    {
        [JsonPropertyName("flavor_text")]
        public string FlavorText { get; set; } = string.Empty;
        [JsonPropertyName("language")]
        public PokeApiNamedResource Language { get; set; } = new();
    }
    public class PokeApiNamedResource
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
    }
}
