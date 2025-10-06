using ITIMVC.IRepo;
using ITIMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace ITIMVC.Repo
{
    public class StudentRepo : GenericRepo<Student>, IStudentRepo
    {
        private readonly AppDbContext db;
        public StudentRepo(AppDbContext context) : base(context)
        {
            db = context;
        }
        public Student GetStudentByIdWithDepartmentsAndCourses(int id)
        {
            return db.Students
                .Include(s => s.Department)
                .Include(s => s.StudentCourses)
                    .ThenInclude(sc => sc.Course)
                .FirstOrDefault(s => s.SSN == id);
        }
    }
}
