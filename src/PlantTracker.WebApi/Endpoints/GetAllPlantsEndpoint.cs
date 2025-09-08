using FastEndpoints;
using PlantTracker.WebApi.Constants;
using PlantTracker.WebApi.Interfaces;
using PlantTracker.WebApi.Models;

namespace PlantTracker.WebApi.Endpoints;

public class GetAllPlantsEndpoint(IPlantRepository plantRepository) : EndpointWithoutRequest
{
    public override void Configure()
    {
        Get("/plant");
        Version(1);
        AllowAnonymous();

        Summary(s =>
        {
            s.Summary = "Get all plants";
            s.Description = "Retrieves a list of all plants in the system";
            s.ResponseExamples[200] = new PlantResponse
            {
                Plants =
                [
                    new Plant
                    {
                        Id = Guid.NewGuid(),
                        CommonName = "Fiddle Leaf Fig",
                        ScientificName = "Ficus lyrata",
                        Duration = Duration.Annual,
                        Age = 3,
                        Url = "https://plants.usda.gov/plant-profile/FILY2"
                    }
                ]
            };
            s.Responses[200] = "Plants retrieved successfully";
        });

        Description(b => b
            .Produces<PlantResponse>(200, "application/json"));
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var plants = await plantRepository.GetAllAsync(ct);
        await Send.OkAsync(new PlantResponse() { Plants = plants }, ct);
    }
}