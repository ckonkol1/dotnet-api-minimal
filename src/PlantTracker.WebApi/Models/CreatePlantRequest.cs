using PlantTracker.WebApi.Constants;

namespace PlantTracker.WebApi.Models;

/// <summary>
/// Represents a request to create a new plant with its associated details.
/// </summary>
/// <remarks>This class is used to encapsulate the data required to create a plant record,  including its common
/// and scientific names, age, growth duration, and an optional URL for additional information.</remarks>
public class CreatePlantRequest
{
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
    /// Gets or sets the duration of the event.
    /// </summary>
    public Duration Duration { get; set; }

    /// <summary>
    /// Gets or sets the URL associated with the USDA Plant website.
    /// </summary>
    public string Url { get; set; } = string.Empty;
}