using PlantTracker.WebApi.Models;

namespace PlantTracker.WebApi.Interfaces;

public interface IPlantRepository
{
    Task<Plant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Plant>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Plant> AddAsync(Plant plant, CancellationToken cancellationToken = default);
    Task UpdateAsync(Plant plant, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}