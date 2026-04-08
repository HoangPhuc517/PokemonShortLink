namespace PokemonShortLink.Services.Exceptions
{
    public class PokemonNotFoundException : BaseException
    {
        public string PokemonName { get; }
        
        public PokemonNotFoundException(string pokemonName)
            : base($"Pokemon '{pokemonName}' not found", 404, "Not Found")
        {
            PokemonName = pokemonName;
        }
    }
}
