using Microsoft.EntityFrameworkCore;
using PlantTracker.WebApi.Interfaces;
using PlantTracker.WebApi.Models;

namespace PlantTracker.WebApi.Repository;

/// <summary>
/// Represents a repository for managing <see cref="Plant"/> entities in a database.
/// </summary>
/// <remarks>This repository provides methods for common CRUD operations, including retrieving, adding, updating, 
/// and deleting <see cref="Plant"/> entities. It uses Entity Framework Core for database interactions  and supports
/// asynchronous operations to ensure scalability and responsiveness.</remarks>
/// <param name="options"></param>
public class PlantRepository(DbContextOptions<PlantRepository> options) : DbContext(options), IPlantRepository
{
    public DbSet<Plant> Plants => Set<Plant>();

    public async Task<Plant?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await Plants.FindAsync([id], cancellationToken);
    }

    public async Task<List<Plant>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await Plants.ToListAsync(cancellationToken);
    }

    public async Task<Plant> AddAsync(Plant plant, CancellationToken cancellationToken = default)
    {
        Plants.Add(plant);
        await SaveChangesAsync(cancellationToken);
        return plant;
    }

    public async Task UpdateAsync(Plant plant, CancellationToken cancellationToken = default)
    {
        Plants.Update(plant);
        await SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var plant = await GetByIdAsync(id, cancellationToken);
        if (plant != null)
        {
            Plants.Remove(plant);
            await SaveChangesAsync(cancellationToken);
        }
    }
}