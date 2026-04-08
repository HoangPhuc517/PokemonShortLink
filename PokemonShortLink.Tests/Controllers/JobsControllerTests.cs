using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PokemonShortLink.Tests.Controllers
{
    public class JobsControllerTests
    {
        private readonly Mock<IJobService> _mockService;
        private readonly JobsController _controller;

        public JobsControllerTests()
        {
            _mockService = new Mock<IJobService>();
            _controller = new JobsController(_mockService.Object);

            var httpContext = new DefaultHttpContext();
            httpContext.Request.Scheme = "https";
            httpContext.Request.Host = new HostString("localhost");
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };
        }

        [Fact]
        public async Task GetStatus_WhenJobExists_ShouldReturnOk()
        {
            // Arrange
            var jobId = Guid.NewGuid();
            var response = new JobStatusResponse { JobId = jobId, Status = JobStatus.Pending };
            _mockService.Setup(s => s.GetJobStatusAsync(jobId, It.IsAny<string>()))
                .ReturnsAsync(response);

            // Act
            var result = await _controller.GetStatus(jobId);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult!.Value.Should().Be(response);
        }

        [Fact]
        public async Task GetStatus_WhenJobNotFound_ShouldThrowNotFoundException()
        {
            // Arrange
            var jobId = Guid.NewGuid();
            _mockService.Setup(s => s.GetJobStatusAsync(jobId, It.IsAny<string>()))
                .ReturnsAsync((JobStatusResponse?)null);

            // Act
            Func<Task> act = async () => await _controller.GetStatus(jobId);

            // Assert
            await act.Should().ThrowAsync<NotFoundException>();
        }
    }
}
