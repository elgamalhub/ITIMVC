namespace ITIMVC.Models
{
    public class StudentCourse
    {
        public int StudentSSN { get; set; }
        public int CourseNum { get; set; }
        public virtual Student? Student { get; set; }
        public virtual Course? Course { get; set; }
        public int Grade { get; set; }
    }
}
