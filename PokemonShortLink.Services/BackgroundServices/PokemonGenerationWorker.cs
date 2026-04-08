using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PokemonShortLink.Services.Implementations;

namespace PokemonShortLink.Services.BackgroundServices
{
    public class PokemonGenerationWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly JobQueue _queue;
        private readonly ILogger<PokemonGenerationWorker> _logger;

        public PokemonGenerationWorker(IServiceScopeFactory serviceScopeFactory, JobQueue jobQueue, ILogger<PokemonGenerationWorker> logger)
        {
            _scopeFactory = serviceScopeFactory;
            _queue = jobQueue;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Pokemon Generation Worker started.");
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var jobId = await _queue.DequeueAsync(stoppingToken);
                    _logger.LogInformation("Processing job {JobId}", jobId);
                    
                    await ProcessJobAsync(jobId);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unexpected error in worker loop");
                }
            }
            _logger.LogInformation("Pokemon Generation Worker stopped.");
        }
        private async Task ProcessJobAsync(Guid jobId)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var pokeApiClient = scope.ServiceProvider.GetRequiredService<IPokeApiClient>();
            var settings = scope.ServiceProvider.GetRequiredService<IOptions<AppSettings>>().Value;
            
            var job = await db.Jobs.FindAsync(jobId);
            if (job == null)
            {
                _logger.LogWarning("Job {JobId} not found in database", jobId);
                return;
            }
            try
            {
                
                job.Status = JobStatus.Processing;
                await db.SaveChangesAsync();
                
                var pokemonData = await pokeApiClient.GetPokemonAsync(job.PokemonName);
                
                var shortCode = await GenerateUniqueShortCodeAsync(db);
                
                var resource = new PokemonResource
                {
                    Id = Guid.NewGuid(),
                    JobId = job.Id,
                    ShortCode = shortCode,
                    OwnerId = job.OwnerId,
                    PokemonName = pokemonData.Name,
                    PokemonImage = pokemonData.ImageUrl,
                    Description = pokemonData.Description,
                    IpAddress = job.IpAddress,
                    UserAgent = job.UserAgent,
                    CreatedAt = DateTime.UtcNow,
                    ExpiresAt = DateTime.UtcNow.AddHours(settings.ResourceExpirationHours)
                };

                db.PokemonResources.Add(resource);
                job.Status = JobStatus.Completed;
                job.CompletedAt = DateTime.UtcNow;
                await db.SaveChangesAsync();

                _logger.LogInformation("Job {JobId} completed. ShortCode: {ShortCode}", jobId, shortCode);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Job {JobId} failed: {Error}", jobId, ex.Message);
                job.Status = JobStatus.Failed;
                job.ErrorMessage = ex.Message;
                job.CompletedAt = DateTime.UtcNow;
                await db.SaveChangesAsync();
            }
        }
        

        private static async Task<string> GenerateUniqueShortCodeAsync(AppDbContext db)
        {
            string shortCode;
            int attempts = 0;
            const int maxAttempts = 10;
            do
            {
                shortCode = ShortCodeGenerator.Generate();
                attempts++;
                if (attempts > maxAttempts)
                    throw new InvalidOperationException("Failed to generate unique short code after max attempts");
            } while (await db.PokemonResources.AnyAsync(r => r.ShortCode == shortCode));
            return shortCode;
        }
    }
}
