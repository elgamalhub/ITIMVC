using ITIMVC.IRepo;
using ITIMVC.Models;

namespace ITIMVC.Repo
{
    public class InstructorRepo : GenericRepo<Instructor>, IInstructorRepo
    {
        private readonly AppDbContext db;
        public InstructorRepo(AppDbContext context) : base(context)
        {
            db = context;
        }
    }
}
