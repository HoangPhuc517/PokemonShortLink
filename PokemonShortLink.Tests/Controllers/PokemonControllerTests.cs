using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using PokemonShortLink.API.Extensions;

namespace PokemonShortLink.Tests.Controllers
{
    public class PokemonControllerTests
    {
        private readonly Mock<IPokemonService> _mockService;
        private readonly PokemonController _controller;

        public PokemonControllerTests()
        {
            _mockService = new Mock<IPokemonService>();
            _controller = new PokemonController(_mockService.Object);

            // Mock HttpContext for GetOwnerContext
            var ownerContext = new OwnerContext { OwnerId = "user1" };
            var httpContext = new DefaultHttpContext();
            httpContext.SetOwnerContext(ownerContext);
            httpContext.Request.Scheme = "https";
            httpContext.Request.Host = new HostString("localhost");

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };
        }

        [Fact]
        public async Task Create_ShouldCallServiceAndReturnAccepted()
        {
            // Arrange
            var request = new CreatePokemonRequest { Name = "pikachu" };
            var response = CreatePokemonResponse.NewJob(Guid.NewGuid());
            _mockService.Setup(s => s.CreateAsync(request, It.IsAny<OwnerContext>(), It.IsAny<string>()))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.Create(request);

            // Assert
            result.Should().BeOfType<AcceptedResult>();
            _mockService.Verify(s => s.CreateAsync(request, It.IsAny<OwnerContext>(), "https://localhost"), Times.Once);
        }

        [Fact]
        public async Task GetList_ShouldCallServiceAndReturnOk()
        {
            // Arrange
            var request = new ResourceListRequest();
            var response = new BasePaginatedList<ResourceListResponse>(new List<ResourceListResponse>(), 0, 1, 10);
            _mockService.Setup(s => s.ListResourcesAsync(request, It.IsAny<string>()))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetList(request);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            _mockService.Verify(s => s.ListResourcesAsync(request, "https://localhost"), Times.Once);
        }
    }
}
