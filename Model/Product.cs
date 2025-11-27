using System.ComponentModel.DataAnnotations.Schema;

namespace kodeqa_task_assignment.Model
{
    [Table("product")]
    public class Product
    {
        [Column("ID")]
        public int Id { get; set; }

        [Column("name")]
        public string? Name { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [Column("quantity")]
        public int? Quantity { get; set; }
    }
}
