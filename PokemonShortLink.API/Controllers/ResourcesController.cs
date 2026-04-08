using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PokemonShortLink.API.Extensions;
using PokemonShortLink.Services.Interfaces;

namespace PokemonShortLink.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResourcesController : ControllerBase
    {
        //private readonly IPokemonService _pokemonService;
        //public ResourcesController(IPokemonService pokemonService)
        //{
        //    _pokemonService = pokemonService;
        //}
        ///// <summary>
        ///// Danh sách resources của owner (lấy từ header X-Owner-Id).
        ///// Hỗ trợ phân trang.
        ///// </summary>
        //[HttpGet]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //public async Task<IActionResult> List(
        //    [FromQuery] int page = 1,
        //    [FromQuery] int pageSize = 10)
        //{
        //    var ownerContext = HttpContext.GetOwnerContext();
        //    var result = await _pokemonService.ListByOwnerAsync(ownerContext.OwnerId, page, pageSize);
        //    return Ok(result);  // Trả về PagedResult<ResourceListItem>
        //}
    }
}
