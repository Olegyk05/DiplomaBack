using System.ComponentModel.DataAnnotations;

namespace CourseWorkBack.Models
{
    public class Position
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; }

        public double Price { get; set; }


    }
}
