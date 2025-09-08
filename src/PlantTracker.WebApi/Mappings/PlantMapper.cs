using FastEndpoints;
using PlantTracker.WebApi.Models;

namespace PlantTracker.WebApi.Mappings;

/// <summary>
/// Provides mapping functionality between <see cref="CreatePlantRequest"/>, <see cref="PlantResponse"/>, and <see
/// cref="Plant"/> objects.
/// </summary>
/// <remarks>This class is responsible for converting data transfer objects (DTOs) to and from the domain
/// entity <see cref="Plant"/>. It facilitates the creation of new <see cref="Plant"/> entities from incoming
/// requests and the generation of response objects containing <see cref="Plant"/> data.</remarks>
public class PlantMapper : Mapper<CreatePlantRequest, PlantResponse, Plant>
{
    public override Plant ToEntity(CreatePlantRequest c) => new()
    {
        Id = Guid.NewGuid(),
        CommonName = c.CommonName,
        ScientificName = c.ScientificName,
        Age = c.Age,
        Duration = c.Duration,
        Url = c.Url,
        CreatedDateUtc = DateTimeOffset.UtcNow,
        ModifiedDateUtc = DateTimeOffset.UtcNow
    };

    public override PlantResponse FromEntity(Plant plant) => new()
    {
        Plants = [plant]
    };
}