namespace ITIMVC.Models
{
    public class InstructorCourse
    {
        public int Hour { get; set; }
        public int InstructorSsn { get; set; }
        public int CourseNum { get; set; }
        public virtual Instructor? Instructor { get; set; }
        public virtual Course? Course { get; set; }
    }
}
