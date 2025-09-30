using System.ComponentModel.DataAnnotations;

namespace ITIMVC.Models
{
    public class Course
    {
        [Key]
        public int Num { get; set; }
        public string Name { get; set; }
        public string Topic { get; set; }
        public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
        public virtual ICollection<InstructorCourse> InstructorCourses { get; set; } = new List<InstructorCourse>();
    }
}
