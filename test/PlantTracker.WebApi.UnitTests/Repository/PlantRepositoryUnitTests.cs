using Microsoft.EntityFrameworkCore;
using PlantTracker.WebApi.Constants;
using PlantTracker.WebApi.Models;
using PlantTracker.WebApi.Repository;

namespace PlantTracker.WebApi.UnitTests.Repository;

public class PlantRepositoryUnitTests : IDisposable
{
    private readonly DbContextOptions<PlantRepository> _dbOptions;
    private readonly PlantRepository _repository;

    public PlantRepositoryUnitTests()
    {
        _dbOptions = new DbContextOptionsBuilder<PlantRepository>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _repository = new PlantRepository(_dbOptions);
    }

    [Fact]
    public async Task AddAsync_AddsPlantToDatabase()
    {
        var plant = CreatePlant();
        var result = await _repository.AddAsync(plant);

        Assert.Equal(plant.Id, result.Id);
        var fromDb = await _repository.GetByIdAsync(plant.Id);
        Assert.NotNull(fromDb);
        Assert.Equal(plant.CommonName, fromDb!.CommonName);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenPlantDoesNotExist()
    {
        var result = await _repository.GetByIdAsync(Guid.NewGuid());
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsPlant_WhenExists()
    {
        var plant = await _repository.AddAsync(CreatePlant());
        var result = await _repository.GetByIdAsync(plant.Id);
        Assert.NotNull(result);
        Assert.Equal(plant.Id, result!.Id);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllPlants()
    {
        await _repository.AddAsync(CreatePlant());
        await _repository.AddAsync(CreatePlant());
        var all = await _repository.GetAllAsync();
        Assert.True(all.Count >= 2);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesPlant()
    {
        var plant = await _repository.AddAsync(CreatePlant());
        plant.CommonName = "UpdatedName";
        await _repository.UpdateAsync(plant);

        var updated = await _repository.GetByIdAsync(plant.Id);
        Assert.Equal("UpdatedName", updated!.CommonName);
    }

    [Fact]
    public async Task DeleteAsync_RemovesPlant()
    {
        var plant = await _repository.AddAsync(CreatePlant());
        await _repository.DeleteAsync(plant.Id);

        var deleted = await _repository.GetByIdAsync(plant.Id);
        Assert.Null(deleted);
    }

    [Fact]
    public async Task DeleteAsync_DoesNothing_WhenPlantDoesNotExist()
    {
        // Should not throw
        await _repository.DeleteAsync(Guid.NewGuid());
    }

    [Fact]
    public async Task AddAsync_CancellationRequested_Throws()
    {
        var plant = CreatePlant();
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        await Assert.ThrowsAsync<TaskCanceledException>(() =>
            _repository.AddAsync(plant, cts.Token));
    }

    [Fact]
    public async Task UpdateAsync_CancellationRequested_Throws()
    {
        var plant = await _repository.AddAsync(CreatePlant());
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        await Assert.ThrowsAsync<TaskCanceledException>(() =>
            _repository.UpdateAsync(plant, cts.Token));
    }

    [Fact]
    public async Task DeleteAsync_CancellationRequested_Throws()
    {
        var plant = await _repository.AddAsync(CreatePlant());
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        await Assert.ThrowsAsync<TaskCanceledException>(() =>
            _repository.DeleteAsync(plant.Id, cts.Token));
    }

    private static Plant CreatePlant()
    {
        return new Plant
        {
            Id = Guid.NewGuid(),
            CommonName = "TestPlant",
            ScientificName = "Testus plantus",
            Age = 1,
            Duration = Duration.Annual,
            Url = "https://example.com",
            CreatedDateUtc = DateTimeOffset.UtcNow,
            ModifiedDateUtc = DateTimeOffset.UtcNow
        };
    }

    public void Dispose()
    {
        _repository.Database.EnsureDeleted();
        _repository.Dispose();
    }
}