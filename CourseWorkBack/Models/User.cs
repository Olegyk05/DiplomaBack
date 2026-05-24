using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseWorkBack.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string Login { get; set; }
        public string HashedPassword { get; set; }

        //public DateTime creatingTime { get; set; } = DateTime.Now;

        
        public int Type {  get; set; }

        public string FullName { get; set; }
    }
}

