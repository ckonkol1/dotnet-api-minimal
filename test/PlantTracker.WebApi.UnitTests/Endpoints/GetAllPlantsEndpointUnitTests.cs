using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using PlantTracker.WebApi.Constants;
using PlantTracker.WebApi.Endpoints;
using PlantTracker.WebApi.Interfaces;
using PlantTracker.WebApi.Models;

namespace PlantTracker.WebApi.UnitTests.Endpoints;

public class GetAllPlantsEndpointUnitTests
{
    private readonly Mock<IPlantRepository> _mockRepository;
    private readonly GetAllPlantsEndpoint _endpoint;

    public GetAllPlantsEndpointUnitTests()
    {
        _mockRepository = new Mock<IPlantRepository>();
        _endpoint = Factory.Create<GetAllPlantsEndpoint>(ctx =>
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
        Assert.Contains("/plant", definition.Routes);
        Assert.Contains("GET", definition.Verbs);
        Assert.Equal("1", definition.Version.Current.ToString());
    }

    [Fact]
    public async Task HandleAsync_ReturnsAllPlants()
    {
        // Arrange
        var plants = new List<Plant>
        {
            new Plant
            {
                Id = Guid.NewGuid(),
                CommonName = "Test Plant 1",
                ScientificName = "Testus plantus 1",
                Age = 2,
                Duration = Duration.Annual,
                Url = "https://example.com/1"
            },
            new Plant
            {
                Id = Guid.NewGuid(),
                CommonName = "Test Plant 2",
                ScientificName = "Testus plantus 2",
                Age = 3,
                Duration = Duration.Perennial,
                Url = "https://example.com/2"
            }
        };
        _mockRepository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(plants);

        // Act
        await _endpoint.HandleAsync(CancellationToken.None);

        // Assert
        Assert.Equal(200, _endpoint.HttpContext.Response.StatusCode);
        _mockRepository.Verify(r => r.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_EmptyList_ReturnsEmptyPlants()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Plant>());

        // Act
        await _endpoint.HandleAsync(CancellationToken.None);

        // Assert
        Assert.Equal(200, _endpoint.HttpContext.Response.StatusCode);
        _mockRepository.Verify(r => r.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_RepositoryThrows_PropagatesException()
    {
        // Arrange
        var expectedException = new Exception("DB error");
        _mockRepository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(expectedException);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<Exception>(() => _endpoint.HandleAsync(CancellationToken.None));
        Assert.Same(expectedException, ex);
        _mockRepository.Verify(r => r.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_CancellationRequested_PassesCancellationToken()
    {
        // Arrange
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        _mockRepository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .Returns(async (CancellationToken ct) =>
            {
                await Task.Delay(10, ct);
                return new List<Plant>();
            });

        // Act & Assert
        await Assert.ThrowsAsync<TaskCanceledException>(() => _endpoint.HandleAsync(cts.Token));
    }
}