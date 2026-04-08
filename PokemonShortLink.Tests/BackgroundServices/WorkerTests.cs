using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PokemonShortLink.Services.BackgroundServices;

namespace PokemonShortLink.Tests.BackgroundServices
{
    public class WorkerTests
    {
        private readonly DbContextOptions<AppDbContext> _dbOptions;

        public WorkerTests()
        {
            _dbOptions = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
        }

        [Fact]
        public async Task Worker_ShouldProcessJobSuccessfully()
        {
            // Arrange
            var jobId = Guid.NewGuid();
            using var db = new AppDbContext(_dbOptions);
            db.Jobs.Add(new Job { Id = jobId, PokemonName = "pikachu", Status = JobStatus.Pending });
            await db.SaveChangesAsync();

            var mockQueue = new JobQueue();
            await mockQueue.EnqueueAsync(jobId);

            var mockPokeApi = new Mock<IPokeApiClient>();
            mockPokeApi.Setup(x => x.GetPokemonAsync("pikachu"))
                .ReturnsAsync(new PokemonData { Name = "pikachu", ImageUrl = "url", Description = "desc" });

            var mockOptions = new Mock<IOptions<AppSettings>>();
            mockOptions.Setup(x => x.Value).Returns(new AppSettings { ResourceExpirationHours = 24 });

            var serviceProvider = new ServiceCollection()
                .AddSingleton(db)
                .AddSingleton(mockPokeApi.Object)
                .AddSingleton(mockOptions.Object)
                .BuildServiceProvider();

            var scopeMock = new Mock<IServiceScope>();
            scopeMock.Setup(x => x.ServiceProvider).Returns(serviceProvider);

            var scopeFactoryMock = new Mock<IServiceScopeFactory>();
            scopeFactoryMock.Setup(x => x.CreateScope()).Returns(scopeMock.Object);

            var loggerMock = new Mock<ILogger<PokemonGenerationWorker>>();
            var worker = new PokemonGenerationWorker(scopeFactoryMock.Object, mockQueue, loggerMock.Object);

            var cts = new CancellationTokenSource();

            // Act
            var workerTask = worker.StartAsync(cts.Token);
            
            // Wait a bit for the worker to process the job
            await Task.Delay(500);
            await cts.CancelAsync();
            await worker.StopAsync(new CancellationToken());

            // Assert
            var updatedJob = await db.Jobs.FindAsync(jobId);
            updatedJob.Should().NotBeNull();
            updatedJob!.Status.Should().Be(JobStatus.Completed);
            
            var resource = await db.PokemonResources.FirstOrDefaultAsync(r => r.JobId == jobId);
            resource.Should().NotBeNull();
            resource!.PokemonName.Should().Be("pikachu");
        }
    }
}
