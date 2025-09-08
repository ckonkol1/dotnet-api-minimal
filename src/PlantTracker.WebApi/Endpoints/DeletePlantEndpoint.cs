using FastEndpoints;
using PlantTracker.WebApi.Interfaces;
using PlantTracker.WebApi.Models;

namespace PlantTracker.WebApi.Endpoints;

public class DeletePlantEndpoint(IPlantRepository plantRepository) : EndpointWithoutRequest
{
    public override void Configure()
    {
        Delete("/plant/{id:guid}");
        Version(1);
        AllowAnonymous();

        Summary(s =>
        {
            s.Summary = "Delete Plant";
            s.Description = "Delete an Existing Plant";
            s.Params["Id"] = "The unique identifier of the plant";
            s.Responses[204] = "No Content";
            s.Responses[400] = "Validation Failure";
            s.Responses[500] = "Internal Server Error";
        });

        Description(b => b
            .Produces<PlantResponse>(204)
            .ProducesProblem(400)
            .ProducesProblem(500));
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var id = Route<Guid>("id");
        await plantRepository.DeleteAsync(id, ct);
        await Send.NoContentAsync(ct);
    }
}