using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseWorkBack.Models
{
    public class CategoryLinks
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(Position))]
        public int LinkedPosition { get; set; }
        [ForeignKey(nameof(PositionCategory))]
        public int LinkedCategory { get; set; }

    }
}
