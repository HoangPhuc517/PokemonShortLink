namespace PokemonShortLink.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PokemonController : ControllerBase
    {
        private readonly IPokemonService _pokemonService;
        public PokemonController(IPokemonService pokemonService)
        {
            _pokemonService = pokemonService;
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePokemonRequest request)
        {
            var ownerContext = HttpContext.GetOwnerContext();
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            
            var result = await _pokemonService.CreateAsync(request, ownerContext, baseUrl);
            if (result.IsExisting)
            {
                return Ok(result);
            }
            return Accepted(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] ResourceListRequest request)
        {
            var ownerContext = HttpContext.GetOwnerContext();
            var baseUrl = $"{Request.Scheme}://{Request.Host}";

            var result = await _pokemonService.ListResourcesAsync(request, baseUrl);
            return Ok(result);
        }
    }
}
