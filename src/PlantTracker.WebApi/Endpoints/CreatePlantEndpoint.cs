using FastEndpoints;
using PlantTracker.WebApi.Constants;
using PlantTracker.WebApi.Interfaces;
using PlantTracker.WebApi.Mappings;
using PlantTracker.WebApi.Models;

namespace PlantTracker.WebApi.Endpoints;

public class CreatePlantEndpoint(IPlantRepository plantRepository) : Endpoint<CreatePlantRequest, PlantResponse, PlantMapper>
{
    public override void Configure()
    {
        Post("/plant");
        AllowAnonymous();
        Version(1);

        Summary(s =>
        {
            s.Summary = "Create Plant";
            s.Description = "Create a New Plant";
            s.ExampleRequest = new CreatePlantRequest
            {
                CommonName = "Fiddle Leaf Fig",
                ScientificName = "Ficus lyrata",
                Duration = Duration.Perennial,
                Age = 1,
                Url = "https://plants.usda.gov/plant-profile/FILY2"
            };
            s.ResponseExamples[201] = new PlantResponse
            {
                Plants =
                [
                    new Plant
                    {
                        Id = Guid.NewGuid(),
                        CommonName = "Fiddle Leaf Fig",
                        ScientificName = "Ficus lyrata",
                        Duration = Duration.Perennial,
                        Age = 1,
                        Url = "https://plants.usda.gov/plant-profile/FILY2"
                    }
                ]
            };
            s.Responses[400] = "Validation Failure";
            s.Responses[500] = "Internal Server Error";
        });

        Description(b => b
            .Produces<PlantResponse>(201, "application/json")
            .ProducesProblem(400)
            .ProducesProblem(500));
    }

    public override async Task HandleAsync(CreatePlantRequest plant, CancellationToken ct)
    {
        var newPlant = Map.ToEntity(plant);
        await plantRepository.AddAsync(newPlant, ct);
        await Send.CreatedAtAsync($"/plant", null, new PlantResponse() { Plants = [newPlant] }, cancellation: ct);
    }
}