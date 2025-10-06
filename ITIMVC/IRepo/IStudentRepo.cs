using ITIMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace ITIMVC.IRepo
{
    public interface IStudentRepo : IGenericRepo<Student>
    {
        Student GetStudentByIdWithDepartmentsAndCourses(int id);
        
    }
}
