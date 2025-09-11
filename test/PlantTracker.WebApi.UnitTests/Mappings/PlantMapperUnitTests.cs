using PlantTracker.WebApi.Constants;
using PlantTracker.WebApi.Mappings;
using PlantTracker.WebApi.Models;

namespace PlantTracker.WebApi.UnitTests.Mappings;

public class PlantMapperUnitTests
{
    [Fact]
    public void ToEntity_MapsAllPropertiesCorrectly()
    {
        // Arrange
        var now = DateTimeOffset.UtcNow;
        var request = new CreatePlantRequest
        {
            CommonName = "Fiddle Leaf Fig",
            ScientificName = "Ficus lyrata",
            Age = 3,
            Duration = Duration.Perennial,
            Url = "https://plants.usda.gov/plant-profile/FILY2"
        };
        var mapper = new PlantMapper();

        // Act
        var plant = mapper.ToEntity(request);

        // Assert
        Assert.NotEqual(Guid.Empty, plant.Id);
        Assert.Equal(request.CommonName, plant.CommonName);
        Assert.Equal(request.ScientificName, plant.ScientificName);
        Assert.Equal(request.Age, plant.Age);
        Assert.Equal(request.Duration, plant.Duration);
        Assert.Equal(request.Url, plant.Url);
        Assert.True((plant.CreatedDateUtc - now).TotalSeconds < 5);
        Assert.True((plant.ModifiedDateUtc - now).TotalSeconds < 5);
    }

    [Fact]
    public void FromEntity_MapsPlantToResponse()
    {
        // Arrange
        var plant = new Plant
        {
            Id = Guid.NewGuid(),
            CommonName = "Snake Plant",
            ScientificName = "Sansevieria trifasciata",
            Age = 5,
            Duration = Duration.Annual,
            Url = "https://plants.usda.gov/plant-profile/SATR12",
            CreatedDateUtc = DateTimeOffset.UtcNow.AddDays(-10),
            ModifiedDateUtc = DateTimeOffset.UtcNow
        };
        var mapper = new PlantMapper();

        // Act
        var response = mapper.FromEntity(plant);

        // Assert
        Assert.NotNull(response);
        Assert.NotNull(response.Plants);
        Assert.Single(response.Plants);
        var mapped = response.Plants.First();
        Assert.Equal(plant.Id, mapped.Id);
        Assert.Equal(plant.CommonName, mapped.CommonName);
        Assert.Equal(plant.ScientificName, mapped.ScientificName);
        Assert.Equal(plant.Age, mapped.Age);
        Assert.Equal(plant.Duration, mapped.Duration);
        Assert.Equal(plant.Url, mapped.Url);
        Assert.Equal(plant.CreatedDateUtc, mapped.CreatedDateUtc);
        Assert.Equal(plant.ModifiedDateUtc, mapped.ModifiedDateUtc);
    }
}