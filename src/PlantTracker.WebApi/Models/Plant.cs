using PlantTracker.WebApi.Constants;

namespace PlantTracker.WebApi.Models;

/// <summary>
/// Represents a plant with its associated details, including identification, classification, and metadata.
/// </summary>
/// <remarks>This class provides properties to store information about a plant, such as its common and scientific
/// names,  age, duration type, and metadata for creation and modification timestamps. It is designed to be used in 
/// applications that manage plant-related data.</remarks>
public class Plant
{
    /// <summary>
    /// Gets or sets the unique identifier for the plant.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Gets or sets the common name associated with the plant.
    /// </summary>
    public string CommonName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the scientific name of the species.
    /// </summary>
    public string ScientificName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the age of the plant.
    /// </summary>
    public int Age { get; set; }

    /// <summary>
    /// Gets or sets the duration of the plant.
    /// </summary>
    public Duration Duration { get; set; } = Duration.Unknown;

    /// <summary>
    /// Gets or sets the URL associated with the USDA Plant Website.
    /// </summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the date and time, in Coordinated Universal Time (UTC), when the entity was created.
    /// </summary>
    public DateTimeOffset CreatedDateUtc { get; set; }

    /// <summary>
    /// Gets or sets the date and time, in Coordinated Universal Time (UTC), when the entity was last modified.
    /// </summary>
    public DateTimeOffset ModifiedDateUtc { get; set; }
}