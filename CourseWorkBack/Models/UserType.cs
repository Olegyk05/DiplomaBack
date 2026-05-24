using System.ComponentModel.DataAnnotations;

namespace CourseWorkBack.Models
{
    public class UserType
    {
        [Key]
        public int Id { get; set; }
        public string TypeName { get; set; }
    }
}
