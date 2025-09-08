namespace PlantTracker.WebApi.Models
{
    /// <summary>
    /// Represents a response containing a collection of plants.
    /// </summary>
    /// <remarks>This class is typically used to encapsulate the result of an operation that retrieves plant
    /// data.</remarks>
    public class PlantResponse
    {
        /// <summary>
        /// Gets or sets the collection of plants managed by this instance.
        /// </summary>
        public List<Plant> Plants { get; set; } = [];
    }
}