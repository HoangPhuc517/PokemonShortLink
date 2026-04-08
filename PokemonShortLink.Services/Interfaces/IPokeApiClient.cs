namespace PokemonShortLink.Services.Interfaces
{
    public interface IPokeApiClient
    {
        Task<PokemonData> GetPokemonAsync(string name);
    }
}
