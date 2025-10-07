using ITIMVC.Filters;
using ITIMVC.IRepo;
using ITIMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ITIMVC.Controllers
{
    [Authorize]
    public class StudentController : Controller
    {
        private readonly IStudentRepo _studentRepo;
        private readonly IDepartmentRepo _departmentRepo;
        public StudentController(IStudentRepo studentRepo, IDepartmentRepo departmentRepo)
        {
            _studentRepo = studentRepo;
            _departmentRepo = departmentRepo;
        }
        public IActionResult GetAll()
        {
            var students = _studentRepo.GetAll(s => s.Department);
            //var students = _context.Students.Include(s=>s.Department).ToList();
            return View(students);
        }
        [CheckUserFilter]
        public IActionResult GetOne(int id)
        {
            //var student = _context.Students
            //        .Include(s => s.Department)
            //        .Include(s => s.StudentCourses)
            //            .ThenInclude(sc => sc.Course)
            //        .FirstOrDefault(s => s.SSN == id);
            var student = _studentRepo.GetStudentByIdWithDepartmentsAndCourses(id);
            if (student is null)
                return NotFound();
            return View(student);
        }
        public IActionResult Add()
        {
            ViewBag.Departments = _departmentRepo.GetAll(); //_context.Departments.ToList();
            return View();
        }
        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (student == null)
            {
                ViewBag.Departments = _departmentRepo.GetAll(); //_context.Departments.ToList();
                return View();
            }
            else if (student.Name == null || student.Age == 0)
            {
                ViewBag.Departments = _departmentRepo.GetAll(); //_context.Departments.ToList();
                return View(student);
            }
            _studentRepo.Add(student);
            _studentRepo.Save();
            //_context.Students.Add(student);
            //_context.SaveChanges();
            return RedirectToAction("GetAll");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var student = _studentRepo.Get(s=>s.SSN ==id); //_context.Students.Find(id);
            if (student is null)
                return NotFound();
            ViewBag.Departments = _departmentRepo.GetAll(); //_context.Departments.ToList();
            return View(student);
        }
        [HttpPost]
        public IActionResult Edit(Student student)
        {
            if (student == null)
            {
                ViewBag.Departments = _departmentRepo.GetAll(); //_context.Departments.ToList();
                return View();
            }
            else if (student.Name == null || student.Age == 0)
            {
                ViewBag.Departments = _departmentRepo.GetAll(); //_context.Departments.ToList();
                return View(student);
            }
            _studentRepo.Update(student);
            _studentRepo.Save();
            //_context.Students.Update(student);
            //_context.SaveChanges();
            return RedirectToAction("GetAll");
        }
        [HttpGet]
        public IActionResult ConfirmDelete(int id)
        {
            var student = _studentRepo.Get(s => s.SSN == id); //_context.Students.Find(id);
            if (student is null)
                return NotFound();
            return View(student);
        }
        [HttpPost]
        public IActionResult Delete(int SSN)
        {
            var student = _studentRepo.Get(s => s.SSN == SSN); //_context.Students.Find(SSN);
            if (student is null)
                return NotFound();
            _studentRepo.Delete(student);
            _studentRepo.Save();
            //_context.Students.Remove(student);
            //_context.SaveChanges();
            return RedirectToAction("GetAll");
        }
    }
}
