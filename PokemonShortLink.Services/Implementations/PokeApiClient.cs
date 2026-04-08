using PokemonShortLink.Services.Exceptions;
using PokemonShortLink.Services.Interfaces;
using PokemonShortLink.Services.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;

namespace PokemonShortLink.Services.Implementations
{
    public class PokeApiClient : IPokeApiClient
    {
        private readonly HttpClient _httpClient;
        public PokeApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<PokemonData> GetPokemonAsync(string name)
        {
            var normalizedName = name.ToLowerInvariant().Trim();
            
            var pokemonResponse = await _httpClient.GetAsync($"pokemon/{normalizedName}");
            if (pokemonResponse.StatusCode == HttpStatusCode.NotFound)
                throw new PokemonNotFoundException(normalizedName);
            pokemonResponse.EnsureSuccessStatusCode();
            var pokemon = await pokemonResponse.Content
                .ReadFromJsonAsync<PokeApiPokemonResponse>();
            
            var description = await GetDescriptionAsync(normalizedName);
            return new PokemonData
            {
                Name = pokemon?.Name ?? normalizedName,
                ImageUrl = pokemon?.Sprites?.FrontDefault ?? string.Empty,
                Description = description
            };
        }
        private async Task<string> GetDescriptionAsync(string name)
        {
            try
            {
                var response = await _httpClient.GetAsync($"pokemon-species/{name}");
                if (!response.IsSuccessStatusCode)
                    return "No description available.";
                var species = await response.Content
                    .ReadFromJsonAsync<PokeApiSpeciesResponse>();
                
                var englishEntry = species?.FlavorTextEntries
                    .FirstOrDefault(e => e.Language.Name == "en");
                if (englishEntry == null)
                    return "No description available."; 

                return englishEntry.FlavorText
                    .Replace("\n", " ")
                    .Replace("\f", " ")
                    .Replace("\r", " ")
                    .Trim();
            }
            catch
            {
                return "No description available.";
            }
        }
    }
}
