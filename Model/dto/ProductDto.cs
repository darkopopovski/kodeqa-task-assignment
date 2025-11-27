using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace kodeqa_task_assignment.Model.dto
{
    public class ProductDto
    {
        [JsonPropertyName("ID")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("quantity")]
        public int? Quantity { get; set; }
    }
}
