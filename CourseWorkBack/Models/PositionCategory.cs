using System.ComponentModel.DataAnnotations;

namespace CourseWorkBack.Models
{

    public class PositionCategory
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
