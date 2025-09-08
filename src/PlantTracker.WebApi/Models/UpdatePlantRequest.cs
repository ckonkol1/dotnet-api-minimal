using PlantTracker.WebApi.Constants;

namespace PlantTracker.WebApi.Models
{
    /// <summary>
    /// Represents a request to update the details of a plant, including its common name, scientific name, age,
    /// duration, and associated URL.
    /// </summary>
    /// <remarks>This class is typically used to encapsulate the data required to update a plant's information
    /// in a system.  All properties are optional, allowing partial updates where only specific fields are
    /// modified.</remarks>
    public class UpdatePlantRequest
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
        public int? Age { get; set; }

        /// <summary>
        /// Gets or sets the duration of the plant.
        /// </summary>
        public Duration? Duration { get; set; }

        /// <summary>
        /// Gets or sets the URL associated with the USDA Plant website.
        /// </summary>
        public string Url { get; set; } = string.Empty;
    }
}