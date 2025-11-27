using System.Text.Json.Serialization;

namespace kodeqa_task_assignment.Model.request
{
    public class ProductRequest
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("quantity")]
        public int? Quantity { get; set; }
    }
}
