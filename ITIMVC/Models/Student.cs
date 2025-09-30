using System.ComponentModel.DataAnnotations;

namespace ITIMVC.Models
{
    public class Student
    {
        [Key]
        public int SSN { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string? Address { get; set; }
        public string? Image { get; set; }
        public int? DepartmentId { get; set; }
        public virtual Department? Department { get; set; }
        public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
    }
}
