using ITIMVC.Filters;
using ITIMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ITIMVC.Controllers
{
    public class StudentController : Controller
    {
        private AppDbContext _context = new AppDbContext();
        public IActionResult GetAll()
        {
            var students = _context.Students.Include(s=>s.Department).ToList();
            return View(students);
        }
        [CheckUserFilter]
        public IActionResult GetOne(int id)
        {
           var student = _context.Students
                    .Include(s => s.Department) 
                    .Include(s => s.StudentCourses)
                        .ThenInclude(sc => sc.Course) 
                    .FirstOrDefault(s => s.SSN == id); 
            if (student is null)
                return NotFound();
            return View(student);
        }
        public IActionResult Add()
        {
            ViewBag.Departments = _context.Departments.ToList();
            return View();
        }
        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (student == null)
            {
                ViewBag.Departments = _context.Departments.ToList();
                return View();
            }
            else if (student.Name == null || student.Age == 0)
            {
                ViewBag.Departments = _context.Departments.ToList();
                return View(student);
            }
            _context.Students.Add(student);
            _context.SaveChanges();
            return RedirectToAction("GetAll");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var student = _context.Students.Find(id);
            if (student is null)
                return NotFound();
            ViewBag.Departments = _context.Departments.ToList();
            return View(student);
        }
        [HttpPost]
        public IActionResult Edit(Student student)
        {
            if (student == null)
            {
                ViewBag.Departments = _context.Departments.ToList();
                return View();
            }
            else if (student.Name == null || student.Age == 0)
            {
                ViewBag.Departments = _context.Departments.ToList();
                return View(student);
            }
            _context.Update(student);
            _context.SaveChanges();
            return RedirectToAction("GetAll");
        }
        [HttpGet]
        public IActionResult ConfirmDelete(int id)
        {
            var student = _context.Students.Find(id);
            if (student is null)
                return NotFound();
            return View(student);
        }
        [HttpPost]
        public IActionResult Delete(int SSN)
        {
            var student = _context.Students.Find(SSN);
            if (student is null)
                return NotFound();
            _context.Students.Remove(student);
            _context.SaveChanges();
            return RedirectToAction("GetAll");
        }
    }
}
