namespace PokemonShortLink.API.Controllers
{
    [Route("s")]
    [ApiController]
    public class ShortLinkController : ControllerBase
    {
        private readonly IPokemonService _pokemonService;
        public ShortLinkController(IPokemonService pokemonService)
        {
            _pokemonService = pokemonService;
        }


        [HttpGet("{shortCode}")]
        public async Task<IActionResult> Resolve(string shortCode)
        {
            var result = await _pokemonService.GetByShortCodeAsync(shortCode);
            
            if (result == null)
            {
                throw new NotFoundException($"Short link '{shortCode}' not found");
            }
            
            return Ok(result);
        }
    }
}
