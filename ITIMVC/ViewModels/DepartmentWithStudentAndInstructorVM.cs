using ITIMVC.Models;

namespace ITIMVC.ViewModels
{
    public class DepartmentWithStudentAndInstructorVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Manger { get; set; }
        public int StudentCount { get; set; }
        public int InstructorCount { get; set; }
        public List<Student>? Students { get; set; }
        public List<Instructor>? Instructors { get; set; }
        public string CustomMessage { get; set; }
    }
}
