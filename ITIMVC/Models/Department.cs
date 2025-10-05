namespace ITIMVC.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Manger { get; set; }
        public virtual ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
        public string Location { get; set; }
    }
}
