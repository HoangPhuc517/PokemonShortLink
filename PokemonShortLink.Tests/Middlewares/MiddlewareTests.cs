using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using PokemonShortLink.API.Middlewares;
using System.Text.Json;

namespace PokemonShortLink.Tests.Middlewares
{
    public class MiddlewareTests
    {
        [Fact]
        public async Task OwnerIdentificationMiddleware_WhenHeaderMissing_ShouldReturn401()
        {
            // Arrange
            var loggerMock = new Mock<ILogger<OwnerIdentificationMiddleware>>();
            var middleware = new OwnerIdentificationMiddleware(
                next: (innerHttpContext) => Task.CompletedTask,
                logger: loggerMock.Object);

            var context = new DefaultHttpContext();
            context.Request.Path = "/api/pokemon";

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            context.Response.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
        }

        [Fact]
        public async Task OwnerIdentificationMiddleware_WhenHeaderPresent_ShouldSetOwnerContext()
        {
            // Arrange
            var loggerMock = new Mock<ILogger<OwnerIdentificationMiddleware>>();
            var middleware = new OwnerIdentificationMiddleware(
                next: (innerHttpContext) => Task.CompletedTask,
                logger: loggerMock.Object);

            var context = new DefaultHttpContext();
            context.Request.Path = "/api/pokemon";
            context.Request.Headers["X-Owner-Id"] = "taiguyen";

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            var ownerContext = context.GetOwnerContext();
            ownerContext.Should().NotBeNull();
            ownerContext.OwnerId.Should().Be("taiguyen");
        }

        [Fact]
        public async Task GlobalExceptionMiddleware_WhenNotFoundException_ShouldReturn404()
        {
            // Arrange
            var loggerMock = new Mock<ILogger<GlobalExceptionMiddleware>>();
            var middleware = new GlobalExceptionMiddleware(
                next: (innerHttpContext) => throw new NotFoundException("Not found"),
                logger: loggerMock.Object);

            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            context.Response.StatusCode.Should().Be(StatusCodes.Status404NotFound);
            context.Response.ContentType.Should().Contain("application/json");
        }
    }
}
