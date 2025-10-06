using ITIMVC.IRepo;
using ITIMVC.Models;

namespace ITIMVC.Repo
{
    public class DepartmentRepo : GenericRepo<Department>, IDepartmentRepo
    {
        private readonly AppDbContext db;
        public DepartmentRepo(AppDbContext context) : base(context)
        {
            db = context;
        }
    }
}
