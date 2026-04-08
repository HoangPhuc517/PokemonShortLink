namespace PokemonShortLink.Services.Interfaces
{
    public interface IJobService
    {
        Task<JobStatusResponse?> GetJobStatusAsync(Guid jobId, string baseUrl);
    }
}
