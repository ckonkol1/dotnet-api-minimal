using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using PlantTracker.WebApi.Constants;
using PlantTracker.WebApi.Endpoints;
using PlantTracker.WebApi.Interfaces;
using PlantTracker.WebApi.Models;

namespace PlantTracker.WebApi.UnitTests.Endpoints;

public class GetPlantByIdEndpointUnitTests
{
    private readonly Mock<IPlantRepository> _mockRepository;
    private readonly GetPlantByIdEndpoint _endpoint;

    public GetPlantByIdEndpointUnitTests()
    {
        _mockRepository = new Mock<IPlantRepository>();
        _endpoint = Factory.Create<GetPlantByIdEndpoint>(ctx =>
        {
            ctx.AddTestServices(s =>
            {
                s.AddTransient(_ => _mockRepository.Object);
                s.AddTransient<IHttpContextAccessor, HttpContextAccessor>();
            });
        });
    }

    [Fact]
    public void Configure_ShouldSetupEndpointCorrectly()
    {
        _endpoint.Configure();
        var definition = _endpoint.Definition;
        Assert.Contains("/plant/{id}", definition.Routes);
        Assert.Contains("GET", definition.Verbs);
        Assert.Equal("1", definition.Version.Current.ToString());
    }

    [Fact]
    public async Task HandleAsync_ValidId_ReturnsPlant()
    {
        // Arrange
        var plantId = Guid.NewGuid();
        var plant = new Plant
        {
            Id = plantId,
            CommonName = "Test Plant",
            ScientificName = "Testus plantus",
            Age = 2,
            Duration = Duration.Annual,
            Url = "https://example.com"
        };
        _endpoint.HttpContext.Request.RouteValues["id"] = plantId.ToString();
        _mockRepository.Setup(r => r.GetByIdAsync(plantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(plant);

        // Act
        await _endpoint.HandleAsync(CancellationToken.None);

        // Assert
        Assert.Equal(200, _endpoint.HttpContext.Response.StatusCode);
        _mockRepository.Verify(r => r.GetByIdAsync(plantId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_NotFound_Returns404()
    {
        // Arrange
        var plantId = Guid.NewGuid();
        _endpoint.HttpContext.Request.RouteValues["id"] = plantId.ToString();
        _mockRepository.Setup(r => r.GetByIdAsync(plantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Plant?)null);

        // Act
        await _endpoint.HandleAsync(CancellationToken.None);

        // Assert
        Assert.Equal(404, _endpoint.HttpContext.Response.StatusCode);
        _mockRepository.Verify(r => r.GetByIdAsync(plantId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_RepositoryThrows_PropagatesException()
    {
        // Arrange
        var plantId = Guid.NewGuid();
        _endpoint.HttpContext.Request.RouteValues["id"] = plantId.ToString();
        var expectedException = new Exception("DB error");
        _mockRepository.Setup(r => r.GetByIdAsync(plantId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(expectedException);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<Exception>(() => _endpoint.HandleAsync(CancellationToken.None));
        Assert.Same(expectedException, ex);
        _mockRepository.Verify(r => r.GetByIdAsync(plantId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_CancellationRequested_PassesCancellationToken()
    {
        // Arrange
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        var plantId = Guid.NewGuid();
        _endpoint.HttpContext.Request.RouteValues["id"] = plantId.ToString();
        _mockRepository.Setup(r => r.GetByIdAsync(plantId, It.IsAny<CancellationToken>()))
            .Returns(async (Guid _, CancellationToken ct) =>
            {
                await Task.Delay(10, ct);
                return null;
            });

        // Act & Assert
        await Assert.ThrowsAsync<TaskCanceledException>(() => _endpoint.HandleAsync(cts.Token));
    }
}