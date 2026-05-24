using System.ComponentModel.DataAnnotations;

namespace CourseWorkBack.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }
        public int Status { get; set; }

        public DateTime CreationTime { get; set; } = DateTime.Now;
        public DateTime CompletionTime { get; set; }

    }
}
