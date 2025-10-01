using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ITIMVC.Models
{
    public class Course
    {
        [Key]
        public int Num { get; set; }
        [Remote(action: "ValidateUniqueName", controller: "Courses", AdditionalFields = nameof(Num), ErrorMessage = "this is Course is Already Exsist!")]
        public string Name { get; set; }
        public string Topic { get; set; }
        public int Degree { get; set; }
        [Remote(action: "ValidateMinDegree", controller: "Courses", AdditionalFields = nameof(Degree), ErrorMessage = "MinDegree must be less than or equal to Degree")]
        public int MinDegree { get; set; }
        public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
        public virtual ICollection<InstructorCourse> InstructorCourses { get; set; } = new List<InstructorCourse>();
    }
}
