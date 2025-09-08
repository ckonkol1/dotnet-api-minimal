using FastEndpoints;
using PlantTracker.WebApi.Constants;
using PlantTracker.WebApi.Models;
using PlantTracker.WebApi.Repository;

namespace PlantTracker.WebApi.Endpoints
{
    public class UpdatePlantEndpoint(PlantRepository plantRepository) : Endpoint<UpdatePlantRequest, PlantResponse>
    {
        public override void Configure()
        {
            Patch("/plant/{id:guid}");
            Version(1);
            AllowAnonymous();

            Summary(s =>
            {
                s.Summary = "Update Plant";
                s.Description = "Update an Existing Plant";
                s.Params["Id"] = "The unique identifier of the plant";
                s.ExampleRequest = new UpdatePlantRequest
                {
                    CommonName = "Fiddle Leaf Fig",
                    ScientificName = "Ficus lyrata",
                    Duration = Duration.Annual,
                    Age = 3,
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
                            Duration = Duration.Annual,
                            Age = 3,
                            Url = "https://plants.usda.gov/plant-profile/FILY2"
                        }
                    ]
                };
                s.Responses[201] = "Plant updated successfully";
                s.Responses[400] = "Validation Failure";
                s.Responses[500] = "Internal Server Error";
            });

            Description(b => b
                .Produces<PlantResponse>(201, "application/json")
                .ProducesProblem(400)
                .ProducesProblem(500));
        }

        public override async Task HandleAsync(UpdatePlantRequest updatePlant, CancellationToken ct)
        {
            var id = Route<Guid>("id");
            var plant = await plantRepository.GetByIdAsync(id, ct);

            if (plant is null)
            {
                await Send.NotFoundAsync(ct);
                return;
            }

            if (!string.IsNullOrWhiteSpace(updatePlant.CommonName))
            {
                plant.CommonName = updatePlant.CommonName;
            }

            if (!string.IsNullOrWhiteSpace(updatePlant.ScientificName))
            {
                plant.ScientificName = updatePlant.ScientificName;
            }

            if (updatePlant.Duration != null && Enum.IsDefined((Duration)updatePlant.Duration) && (updatePlant.Duration != plant.Duration))
            {
                plant.Duration = (Duration)updatePlant.Duration;
            }

            if (!string.IsNullOrWhiteSpace(updatePlant.Url))
            {
                plant.Url = updatePlant.Url;
            }

            if (updatePlant.Age != int.MinValue && updatePlant.Age != null)
            {
                plant.Age = (int)updatePlant.Age;
            }

            plant.ModifiedDateUtc = DateTime.UtcNow;

            await plantRepository.UpdateAsync(plant, ct);
            await Send.OkAsync(new PlantResponse { Plants = [plant] }, ct);
        }
    }
}