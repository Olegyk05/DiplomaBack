using System.ComponentModel.DataAnnotations;
namespace CourseWorkBack.Models
{
    public class Review
    {
        [Key]
        public int Id { get; set; }

        public int ServiceRating { get; set; }
        public int TasteRating { get; set; }
        public int? LinkedOrder { get; set; }
        public string Text { get; set; } = "";


    }
}
