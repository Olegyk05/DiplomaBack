using System.ComponentModel.DataAnnotations;

namespace CourseWorkBack.Models
{
    public class OrderStatus
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
