namespace PokemonShortLink.Tests.Services
{
    public class JobServiceTests
    {
        private readonly DbContextOptions<AppDbContext> _dbOptions;

        public JobServiceTests()
        {
            _dbOptions = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
        }

        [Fact]
        public async Task GetJobStatusAsync_WhenJobExistsWithResource_ShouldReturnCompletedStatus()
        {
            // Arrange
            using var db = new AppDbContext(_dbOptions);
            var jobId = Guid.NewGuid();
            var job = new Job
            {
                Id = jobId,
                Status = JobStatus.Completed,
                PokemonName = "pikachu",
                CreatedAt = DateTime.UtcNow
            };
            var resource = new PokemonResource
            {
                Id = Guid.NewGuid(),
                JobId = jobId,
                ShortCode = "pika123"
            };
            db.Jobs.Add(job);
            db.PokemonResources.Add(resource);
            await db.SaveChangesAsync();

            var service = new JobService(db);

            // Act
            var result = await service.GetJobStatusAsync(jobId, "https://localhost");

            // Assert
            result.Should().NotBeNull();
            result!.Status.Should().Be(JobStatus.Completed);
            result.ShortLink.Should().Be("https://localhost/s/pika123");
        }

        [Fact]
        public async Task GetJobStatusAsync_WhenJobNotFound_ShouldReturnNull()
        {
            // Arrange
            using var db = new AppDbContext(_dbOptions);
            var service = new JobService(db);

            // Act
            var result = await service.GetJobStatusAsync(Guid.NewGuid(), "https://localhost");

            // Assert
            result.Should().BeNull();
        }
    }
}
