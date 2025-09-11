using FastEndpoints;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using PlantTracker.WebApi.Constants;
using PlantTracker.WebApi.Endpoints;
using PlantTracker.WebApi.Interfaces;
using PlantTracker.WebApi.Mappings;
using PlantTracker.WebApi.Models;

namespace PlantTracker.WebApi.UnitTests.Endpoints;

public class CreatePlantEndpointUnitTests
{
    private readonly Mock<IPlantRepository> _mockRepository;
    private readonly CreatePlantEndpoint _createPlantEndpoint;
    private readonly PlantMapper _mapper;

    public CreatePlantEndpointUnitTests()
    {
        _mockRepository = new Mock<IPlantRepository>();
        _mapper = new PlantMapper();

        _createPlantEndpoint = Factory.Create<CreatePlantEndpoint>(ctx =>
        {
            ctx.AddTestServices(s =>
            {
                s.AddTransient(_ => _mockRepository.Object);
                s.AddTransient(_ => new Mock<LinkGenerator>().Object);
            });
        });
    }

    [Fact]
    public void Configure_ShouldSetupEndpointCorrectly()
    {
        // Act
        _createPlantEndpoint.Configure();

        // Assert
        var definition = _createPlantEndpoint.Definition;
        Assert.Contains("/plant", definition.Routes);
        Assert.Contains("POST", definition.Verbs);
        Assert.Equal("1", definition.Version.Current.ToString());
    }

    [Fact]
    public async Task HandleAsync_ValidRequest_ShouldCreatePlantAndReturnResponse()
    {
        // Arrange
        _createPlantEndpoint.Configure();
        var request = new CreatePlantRequest
        {
            CommonName = "Fiddle Leaf Fig",
            ScientificName = "Ficus lyrata",
            Duration = Duration.Perennial,
            Age = 1,
            Url = "https://plants.usda.gov/plant-profile/FILY2"
        };

        Plant? capturedPlant = null;
        _mockRepository
            .Setup(r => r.AddAsync(It.IsAny<Plant>(), It.IsAny<CancellationToken>()))
            .Callback<Plant, CancellationToken>((p, _) => capturedPlant = p)
            .ReturnsAsync((Plant plant, CancellationToken _) => plant);

        // Act
        await _createPlantEndpoint.HandleAsync(request, CancellationToken.None);

        // Assert
        _mockRepository.Verify(
            r => r.AddAsync(It.IsAny<Plant>(), It.IsAny<CancellationToken>()),
            Times.Once);

        Assert.NotNull(capturedPlant);
        Assert.Equal(request.CommonName, capturedPlant!.CommonName);
        Assert.Equal(request.ScientificName, capturedPlant.ScientificName);
        Assert.Equal(request.Duration, capturedPlant.Duration);
        Assert.Equal(request.Age, capturedPlant.Age);
        Assert.Equal(request.Url, capturedPlant.Url);
        Assert.NotEqual(Guid.Empty, capturedPlant.Id);

        // Timestamp assertions
        var nowUtc = DateTimeOffset.UtcNow;
        Assert.True((nowUtc - capturedPlant.CreatedDateUtc).Duration() < TimeSpan.FromSeconds(1));
        Assert.True((nowUtc - capturedPlant.ModifiedDateUtc).Duration() < TimeSpan.FromSeconds(1));
    }

    [Theory]
    [MemberData(nameof(ValidPlantRequests))]
    public void Mapper_ShouldMapRequestToEntity(CreatePlantRequest request)
    {
        // Act
        var entity = _mapper.ToEntity(request);

        // Assert
        Assert.NotNull(entity);
        Assert.Equal(request.CommonName, entity.CommonName);
        Assert.Equal(request.ScientificName, entity.ScientificName);
        Assert.Equal(request.Duration, entity.Duration);
        Assert.Equal(request.Age, entity.Age);
        Assert.Equal(request.Url, entity.Url);
        Assert.NotEqual(Guid.Empty, entity.Id);

        var nowUtc = DateTimeOffset.UtcNow;
        Assert.True((nowUtc - entity.CreatedDateUtc).Duration() < TimeSpan.FromSeconds(1));
        Assert.True((nowUtc - entity.ModifiedDateUtc).Duration() < TimeSpan.FromSeconds(1));
    }

    [Fact]
    public async Task HandleAsync_WhenRepositoryThrows_ShouldPropagateException()
    {
        // Arrange
        var request = new CreatePlantRequest
        {
            CommonName = "Test Plant",
            ScientificName = "Test Species",
            Duration = Duration.Annual,
            Age = 1,
            Url = "https://example.com"
        };

        var expectedException = new Exception("Database error");
        _mockRepository
            .Setup(r => r.AddAsync(It.IsAny<Plant>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(expectedException);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(() => _createPlantEndpoint.HandleAsync(request, CancellationToken.None));
        Assert.Same(expectedException, exception);
    }

    public static TheoryData<CreatePlantRequest> ValidPlantRequests => new()
    {
        new CreatePlantRequest
        {
            CommonName = "Fiddle Leaf Fig",
            ScientificName = "Ficus lyrata",
            Duration = Duration.Perennial,
            Age = 1,
            Url = "https://plants.usda.gov/plant-profile/FILY2"
        },
        new CreatePlantRequest
        {
            CommonName = "Tomato",
            ScientificName = "Solanum lycopersicum",
            Duration = Duration.Annual,
            Age = 1,
            Url = "https://example.com/tomato"
        }
    };
}