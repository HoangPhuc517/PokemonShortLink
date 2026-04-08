namespace PokemonShortLink.Tests.Services
{
    public class PokemonServiceTests
    {
        private readonly DbContextOptions<AppDbContext> _dbOptions;
        private readonly Mock<PokemonShortLink.Services.BackgroundServices.JobQueue> _mockQueue;

        public PokemonServiceTests()
        {
            _dbOptions = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _mockQueue = new Mock<PokemonShortLink.Services.BackgroundServices.JobQueue>();
        }

        [Fact]
        public async Task CreateAsync_WhenResourceExists_ShouldReturnExistingResource()
        {
            // Arrange
            using var db = new AppDbContext(_dbOptions);
            var owner = new OwnerContext { OwnerId = "user1" };
            var pokemonName = "pikachu";
            var existing = new PokemonResource
            {
                Id = Guid.NewGuid(),
                OwnerId = owner.OwnerId,
                PokemonName = pokemonName,
                ShortCode = "pika123",
                ExpiresAt = DateTime.UtcNow.AddHours(1)
            };
            db.PokemonResources.Add(existing);
            await db.SaveChangesAsync();

            var service = new PokemonService(db, _mockQueue.Object);
            var request = new CreatePokemonRequest { Name = pokemonName };

            // Act
            var result = await service.CreateAsync(request, owner, "https://localhost");

            // Assert
            result.IsExisting.Should().BeTrue();
            result.ShortCode.Should().Be(existing.ShortCode);
            result.ShortLink.Should().Be($"https://localhost/s/{existing.ShortCode}");
        }

        [Fact]
        public async Task CreateAsync_WhenNew_ShouldCreateJobAndEnqueue()
        {
            // Arrange
            using var db = new AppDbContext(_dbOptions);
            var owner = new OwnerContext { OwnerId = "user1", IpAddress = "127.0.0.1", UserAgent = "Test" };
            var service = new PokemonService(db, new PokemonShortLink.Services.BackgroundServices.JobQueue());
            var request = new CreatePokemonRequest { Name = "bulbasaur" };

            // Act
            var result = await service.CreateAsync(request, owner, "https://localhost");

            // Assert
            result.IsExisting.Should().BeFalse();
            result.JobId.Should().NotBeNull();
            
            var job = await db.Jobs.FindAsync(result.JobId);
            job.Should().NotBeNull();
            job!.PokemonName.Should().Be("bulbasaur");
            job.Status.Should().Be(JobStatus.Pending);
        }

        [Fact]
        public async Task GetByShortCodeAsync_WhenExpired_ShouldThrowResourceExpiredException()
        {
            // Arrange
            using var db = new AppDbContext(_dbOptions);
            var resource = new PokemonResource
            {
                Id = Guid.NewGuid(),
                ShortCode = "expired",
                ExpiresAt = DateTime.UtcNow.AddHours(-1)
            };
            db.PokemonResources.Add(resource);
            await db.SaveChangesAsync();

            var service = new PokemonService(db, _mockQueue.Object);

            // Act
            Func<Task> act = async () => await service.GetByShortCodeAsync("expired");

            // Assert
            await act.Should().ThrowAsync<ResourceExpiredException>();
        }
    }
}
