namespace PokemonShortLink.Services.Implementations
{
    public class JobService : IJobService
    {
        private readonly AppDbContext _db;
        public JobService(AppDbContext db)
        {
            _db = db;
        }
        public async Task<JobStatusResponse?> GetJobStatusAsync(Guid jobId, string baseUrl)
        {
            // Find job and include Resource
            var job = await _db.Jobs
                .Include(j => j.Resource)
                .FirstOrDefaultAsync(j => j.Id == jobId);
            if (job == null)
                return null;
            var result = new JobStatusResponse
            {
                JobId = job.Id,
                Status = job.Status,
                PokemonName = job.PokemonName,
                CreatedAt = job.CreatedAt,
                CompletedAt = job.CompletedAt
            };
            if (job.Status == JobStatus.Completed && job.Resource != null)
            {
                result.ShortCode = job.Resource.ShortCode;
                result.ShortLink = $"{baseUrl}/s/{job.Resource.ShortCode}";
            }
            
            if (job.Status == JobStatus.Failed)
            {
                result.ErrorMessage = job.ErrorMessage;
            }
            return result;
        }
    }
}
