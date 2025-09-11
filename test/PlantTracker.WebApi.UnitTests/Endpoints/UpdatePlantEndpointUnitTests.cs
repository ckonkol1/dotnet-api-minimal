using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using PlantTracker.WebApi.Constants;
using PlantTracker.WebApi.Endpoints;
using PlantTracker.WebApi.Interfaces;
using PlantTracker.WebApi.Models;

namespace PlantTracker.WebApi.UnitTests.Endpoints;

public class UpdatePlantEndpointUnitTests
{
    private readonly Mock<IPlantRepository> _mockRepository;
    private readonly UpdatePlantEndpoint _endpoint;

    public UpdatePlantEndpointUnitTests()
    {
        _mockRepository = new Mock<IPlantRepository>();
        _endpoint = Factory.Create<UpdatePlantEndpoint>(ctx =>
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
        Assert.Contains("/plant/{id:guid}", definition.Routes);
        Assert.Contains("PATCH", definition.Verbs);
        Assert.Equal("1", definition.Version.Current.ToString());
    }

    [Fact]
    public async Task HandleAsync_ValidUpdate_UpdatesPlantAndReturnsOk()
    {
        // Arrange
        var plantId = Guid.NewGuid();
        var existingPlant = new Plant
        {
            Id = plantId,
            CommonName = "Old Name",
            ScientificName = "Oldus plantus",
            Age = 1,
            Duration = Duration.Annual,
            Url = "https://old.com",
            CreatedDateUtc = DateTimeOffset.UtcNow.AddDays(-1),
            ModifiedDateUtc = DateTimeOffset.UtcNow.AddDays(-1)
        };
        _endpoint.HttpContext.Request.RouteValues["id"] = plantId.ToString();
        _mockRepository.Setup(r => r.GetByIdAsync(plantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingPlant);
        _mockRepository.Setup(r => r.UpdateAsync(existingPlant, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var updateRequest = new UpdatePlantRequest
        {
            CommonName = "New Name",
            ScientificName = "Newus plantus",
            Age = 2,
            Duration = Duration.Perennial,
            Url = "https://new.com"
        };

        // Act
        await _endpoint.HandleAsync(updateRequest, CancellationToken.None);

        // Assert
        Assert.Equal(200, _endpoint.HttpContext.Response.StatusCode);
        Assert.Equal("New Name", existingPlant.CommonName);
        Assert.Equal("Newus plantus", existingPlant.ScientificName);
        Assert.Equal(2, existingPlant.Age);
        Assert.Equal(Duration.Perennial, existingPlant.Duration);
        Assert.Equal("https://new.com", existingPlant.Url);
        _mockRepository.Verify(r => r.UpdateAsync(existingPlant, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_PlantNotFound_ReturnsNotFound()
    {
        // Arrange
        var plantId = Guid.NewGuid();
        _endpoint.HttpContext.Request.RouteValues["id"] = plantId.ToString();
        _mockRepository.Setup(r => r.GetByIdAsync(plantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Plant?)null);

        var updateRequest = new UpdatePlantRequest
        {
            CommonName = "Doesn't matter"
        };

        // Act
        await _endpoint.HandleAsync(updateRequest, CancellationToken.None);

        // Assert
        Assert.Equal(404, _endpoint.HttpContext.Response.StatusCode);
        _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<Plant>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_RepositoryThrows_PropagatesException()
    {
        // Arrange
        var plantId = Guid.NewGuid();
        var existingPlant = new Plant { Id = plantId };
        _endpoint.HttpContext.Request.RouteValues["id"] = plantId.ToString();
        _mockRepository.Setup(r => r.GetByIdAsync(plantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingPlant);
        var expectedException = new Exception("DB error");
        _mockRepository.Setup(r => r.UpdateAsync(existingPlant, It.IsAny<CancellationToken>()))
            .ThrowsAsync(expectedException);

        var updateRequest = new UpdatePlantRequest { CommonName = "X" };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<Exception>(() => _endpoint.HandleAsync(updateRequest, CancellationToken.None));
        Assert.Same(expectedException, ex);
    }

    [Fact]
    public async Task HandleAsync_CancellationRequested_PassesCancellationToken()
    {
        // Arrange
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        var plantId = Guid.NewGuid();
        var existingPlant = new Plant { Id = plantId };
        _endpoint.HttpContext.Request.RouteValues["id"] = plantId.ToString();
        _mockRepository.Setup(r => r.GetByIdAsync(plantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingPlant);
        _mockRepository.Setup(r => r.UpdateAsync(existingPlant, It.IsAny<CancellationToken>()))
            .Returns(async (Plant _, CancellationToken ct) => { await Task.Delay(10, ct); });

        var updateRequest = new UpdatePlantRequest { CommonName = "X" };

        // Act & Assert
        await Assert.ThrowsAsync<TaskCanceledException>(() => _endpoint.HandleAsync(updateRequest, cts.Token));
    }

    [Fact]
    public async Task HandleAsync_PartialUpdate_OnlyUpdatesProvidedFields()
    {
        // Arrange
        var plantId = Guid.NewGuid();
        var existingPlant = new Plant
        {
            Id = plantId,
            CommonName = "Old Name",
            ScientificName = "Oldus plantus",
            Age = 1,
            Duration = Duration.Annual,
            Url = "https://old.com",
            CreatedDateUtc = DateTimeOffset.UtcNow.AddDays(-1),
            ModifiedDateUtc = DateTimeOffset.UtcNow.AddDays(-1)
        };
        _endpoint.HttpContext.Request.RouteValues["id"] = plantId.ToString();
        _mockRepository.Setup(r => r.GetByIdAsync(plantId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingPlant);
        _mockRepository.Setup(r => r.UpdateAsync(existingPlant, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var updateRequest = new UpdatePlantRequest
        {
            CommonName = "Partial Name"
            // Other fields are null
        };

        // Act
        await _endpoint.HandleAsync(updateRequest, CancellationToken.None);

        // Assert
        Assert.Equal(200, _endpoint.HttpContext.Response.StatusCode);
        Assert.Equal("Partial Name", existingPlant.CommonName);
        Assert.Equal("Oldus plantus", existingPlant.ScientificName);
        Assert.Equal(1, existingPlant.Age);
        Assert.Equal(Duration.Annual, existingPlant.Duration);
        Assert.Equal("https://old.com", existingPlant.Url);
        _mockRepository.Verify(r => r.UpdateAsync(existingPlant, It.IsAny<CancellationToken>()), Times.Once);
    }
}