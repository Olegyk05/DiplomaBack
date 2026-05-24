using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CourseWorkBack.Models
{
    public class OrderedPosition
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(Position))]
        public int SelectedPosition {  get; set; }

        [ForeignKey(nameof(Order))]
        public int SelectedOrder { get; set; }
        public int Count { get; set; }
    }
}
