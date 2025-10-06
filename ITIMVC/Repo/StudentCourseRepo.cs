using ITIMVC.IRepo;
using ITIMVC.Models;

namespace ITIMVC.Repo
{
    public class StudentCourseRepo : GenericRepo<StudentCourse>, IStudentCourseRepo
    {
        private readonly AppDbContext db;
        public StudentCourseRepo(AppDbContext context) : base(context)
        {
            db = context;
        }
    }
}
