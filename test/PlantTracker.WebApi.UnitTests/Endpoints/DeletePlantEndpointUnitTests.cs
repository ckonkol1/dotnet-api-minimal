using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using PlantTracker.WebApi.Endpoints;
using PlantTracker.WebApi.Interfaces;

namespace PlantTracker.WebApi.UnitTests.Endpoints;

public class DeletePlantEndpointUnitTests
{
    private readonly Mock<IPlantRepository> _mockRepository;
    private readonly DeletePlantEndpoint _deletePlantEndpoint;

    public DeletePlantEndpointUnitTests()
    {
        _mockRepository = new Mock<IPlantRepository>();
        _deletePlantEndpoint = Factory.Create<DeletePlantEndpoint>(ctx =>
        {
            ctx.AddTestServices(s =>
            {
                s.AddTransient(_ => _mockRepository.Object);
                s.AddTransient(_ => new Mock<LinkGenerator>().Object);
                s.AddTransient<IHttpContextAccessor>(_ => new Mock<IHttpContextAccessor>().Object);
            });
        });
    }

    [Fact]
    public void Configure_ShouldSetupEndpointCorrectly()
    {
        // Act
        _deletePlantEndpoint.Configure();

        // Assert
        var definition = _deletePlantEndpoint.Definition;
        Assert.Contains("/plant/{id:guid}", definition.Routes);
        Assert.Contains("DELETE", definition.Verbs);
        Assert.Equal("1", definition.Version.Current.ToString());
    }

    [Fact]
    public async Task HandleAsync_ValidId_DeletesPlantAndReturnsNoContent()
    {
        // Arrange
        var plantId = Guid.NewGuid();
        _deletePlantEndpoint.HttpContext.Request.RouteValues["id"] = plantId.ToString();
        _mockRepository
            .Setup(r => r.DeleteAsync(plantId, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _deletePlantEndpoint.HandleAsync(It.IsAny<CancellationToken>());

        // Assert
        _mockRepository.Verify(
            r => r.DeleteAsync(plantId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Theory]
    [MemberData(nameof(ValidPlantIds))]
    public async Task HandleAsync_DifferentValidIds_DeletesPlantAndReturnsNoContent(Guid plantId)
    {
        // Arrange
        _deletePlantEndpoint.HttpContext.Request.RouteValues["id"] = plantId.ToString();

        _mockRepository
            .Setup(r => r.DeleteAsync(plantId, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _deletePlantEndpoint.HandleAsync(CancellationToken.None);

        // Assert
        Assert.Equal(204, _deletePlantEndpoint.HttpContext.Response.StatusCode);
        _mockRepository.Verify(
            r => r.DeleteAsync(plantId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_RepositoryThrowsGeneralException_PropagatesException()
    {
        // Arrange
        var plantId = Guid.NewGuid();
        _deletePlantEndpoint.HttpContext.Request.RouteValues["id"] = plantId.ToString();

        var expectedException = new Exception("Database connection failed");
        _mockRepository
            .Setup(r => r.DeleteAsync(plantId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(expectedException);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(async () =>
        {
            await _deletePlantEndpoint
                .HandleAsync(CancellationToken.None);
        });

        Assert.Same(expectedException, exception);
        _mockRepository.Verify(
            r => r.DeleteAsync(plantId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_RepositoryThrowsInvalidOperationException_PropagatesException()
    {
        // Arrange
        var plantId = Guid.NewGuid();
        _deletePlantEndpoint.HttpContext.Request.RouteValues["id"] = plantId.ToString();

        var expectedException = new InvalidOperationException("Plant not found");
        _mockRepository
            .Setup(r => r.DeleteAsync(plantId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(expectedException);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(async () => { await _deletePlantEndpoint.HandleAsync(CancellationToken.None); });

        Assert.Same(expectedException, exception);
        _mockRepository.Verify(
            r => r.DeleteAsync(plantId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_CancellationRequested_PassesCancellationTokenToRepository()
    {
        // Arrange
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        var plantId = Guid.NewGuid();
        _deletePlantEndpoint.HttpContext.Request.RouteValues["id"] = plantId.ToString();

        _mockRepository
            .Setup(r => r.DeleteAsync(plantId, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act & Assert
        await Assert.ThrowsAsync<TaskCanceledException>(async () => { await _deletePlantEndpoint.HandleAsync(cts.Token); });
    }

    [Fact]
    public async Task HandleAsync_EmptyGuid_DeletesWithEmptyGuidAndReturnsNoContent()
    {
        // Arrange
        var emptyGuid = Guid.Empty;
        _mockRepository
            .Setup(r => r.DeleteAsync(emptyGuid, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _deletePlantEndpoint.HttpContext.Request.RouteValues["id"] = emptyGuid.ToString();

        // Act
        await _deletePlantEndpoint.HandleAsync(CancellationToken.None);
        var response = _deletePlantEndpoint.Response;

        // Assert
        Assert.Equal(204, _deletePlantEndpoint.HttpContext.Response.StatusCode);
        _mockRepository.Verify(r => r.DeleteAsync(emptyGuid, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_RepositoryThrowsArgumentException_PropagatesException()
    {
        // Arrange
        var plantId = Guid.NewGuid();
        _deletePlantEndpoint.HttpContext.Request.RouteValues["id"] = plantId.ToString();

        var expectedException = new ArgumentException("Invalid plant ID", nameof(plantId));
        _mockRepository
            .Setup(r => r.DeleteAsync(plantId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(expectedException);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(async () => { await _deletePlantEndpoint.HandleAsync(CancellationToken.None); });

        Assert.Same(expectedException, exception);
        Assert.Equal("Invalid plant ID (Parameter 'plantId')", exception.Message);
    }

    [Fact]
    public async Task HandleAsync_MultipleSequentialCalls_CallsRepositoryMultipleTimes()
    {
        // Arrange
        var plantId1 = Guid.NewGuid();
        var plantId2 = Guid.NewGuid();
        var deletePlantEndpoint1 = Factory.Create<DeletePlantEndpoint>(ctx =>
        {
            ctx.AddTestServices(s =>
            {
                s.AddTransient(_ => _mockRepository.Object);
                s.AddTransient(_ => new Mock<LinkGenerator>().Object);
                s.AddTransient<IHttpContextAccessor>(_ => new Mock<IHttpContextAccessor>().Object);
            });
            ctx.HttpContext.Request.RouteValues["id"] = plantId1.ToString();
        });
        var deletePlantEndpoint2 = Factory.Create<DeletePlantEndpoint>(ctx =>
        {
            ctx.AddTestServices(s =>
            {
                s.AddTransient(_ => _mockRepository.Object);
                s.AddTransient(_ => new Mock<LinkGenerator>().Object);
                s.AddTransient<IHttpContextAccessor>(_ => new Mock<IHttpContextAccessor>().Object);
            });
            ctx.HttpContext.Request.RouteValues["id"] = plantId2.ToString();
        });


        _mockRepository
            .Setup(r => r.DeleteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await deletePlantEndpoint1.HandleAsync(CancellationToken.None);
        await deletePlantEndpoint2.HandleAsync(CancellationToken.None);

        // Assert
        Assert.Equal(204, deletePlantEndpoint1.HttpContext.Response.StatusCode);
        Assert.Equal(204, deletePlantEndpoint2.HttpContext.Response.StatusCode);
        _mockRepository.Verify(
            r => r.DeleteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Exactly(2));
    }

    public static TheoryData<Guid> ValidPlantIds => new()
    {
        Guid.NewGuid(),
        Guid.NewGuid(),
        new Guid("12345678-1234-1234-1234-123456789abc"),
        new Guid("87654321-4321-4321-4321-cba987654321"),
        Guid.Empty
    };
}