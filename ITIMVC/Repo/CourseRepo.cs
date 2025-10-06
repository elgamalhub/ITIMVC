using ITIMVC.IRepo;
using ITIMVC.Models;

namespace ITIMVC.Repo
{
    public class CourseRepo : GenericRepo<Course>, ICourseRepo
    {
        private readonly AppDbContext db;
        public CourseRepo(AppDbContext context) : base(context)
        {
            db = context;
        }
    }
}
