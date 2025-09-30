using System.ComponentModel.DataAnnotations;

namespace ITIMVC.Models
{
    public class Instructor
    {
        [Key]
        public int Ssn { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public decimal Salary { get; set; }
        public int Age { get; set; }
        public string Degree { get; set; }
        public int? DepartmentId { get; set; }
        public virtual Department? Department { get; set; }
        public virtual ICollection<InstructorCourse> InstructorCourses { get; set; } = new List<InstructorCourse>();
    }
}
