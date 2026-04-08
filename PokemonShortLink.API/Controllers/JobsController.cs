namespace PokemonShortLink.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobsController : ControllerBase
    {
        private readonly IJobService _jobService;
        public JobsController(IJobService jobService)
        {
            _jobService = jobService;
        }
        

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetStatus(Guid id)
        {
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var result = await _jobService.GetJobStatusAsync(id, baseUrl);
            if (result == null)
            {
                throw new NotFoundException($"Job '{id}' not found");
            }
            return Ok(result);
        }
    }
}
