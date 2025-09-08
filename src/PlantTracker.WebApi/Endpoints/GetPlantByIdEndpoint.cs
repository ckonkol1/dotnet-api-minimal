using FastEndpoints;
using PlantTracker.WebApi.Constants;
using PlantTracker.WebApi.Interfaces;
using PlantTracker.WebApi.Models;

namespace PlantTracker.WebApi.Endpoints
{
    public class GetPlantByIdEndpoint(IPlantRepository plantRepository) : EndpointWithoutRequest
    {
        public override void Configure()
        {
            Get("/plant/{id}");
            Version(1);
            AllowAnonymous();

            Summary(s =>
            {
                s.Summary = "Get Plant by Id";
                s.Description = "Retrieves a specific plant by its unique identifier.";
                s.Params["Id"] = "The unique identifier of the plant";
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
                s.Responses[200] = "Plant retrieved successfully";
                s.Responses[400] = "Invalid plant ID format";
                s.Responses[404] = "Plant not found";
                s.Responses[500] = "Internal Server Error";
            });

            Description(b => b
                .Produces<PlantResponse>(200, "application/json")
                .ProducesProblem(400)
                .ProducesProblem(404)
                .ProducesProblem(500));
        }

        public override async Task HandleAsync(CancellationToken ct)
        {
            var id = Route<Guid>("id");
            var plant = await plantRepository.GetByIdAsync(id, ct);
            if (plant == null)
            {
                await Send.NotFoundAsync(ct);
                return;
            }

            await Send.OkAsync(new PlantResponse() { Plants = [plant] }, ct);
        }
    }
}