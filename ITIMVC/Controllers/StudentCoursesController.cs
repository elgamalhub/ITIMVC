using ITIMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ITIMVC.Controllers
{
    public class StudentCoursesController : Controller
    {
       AppDbContext _context = new AppDbContext();
        public IActionResult Index()
        {
            var enrollments = _context.StudentCourses
                .Include(sc => sc.Student)
                .Include(sc => sc.Course)
                .ToList();
            return View(enrollments);
        }
        public IActionResult Details(int studentSSN, int courseNum)
        {
            var sc = _context.StudentCourses
                .Include(s => s.Student)
                .Include(c => c.Course)
                .FirstOrDefault(e => e.StudentSSN == studentSSN && e.CourseNum == courseNum);

            if (sc == null) return NotFound();

            return View(sc);
        }
        public IActionResult Create()
        {
            ViewBag.Students = _context.Students.ToList();
            ViewBag.Courses = _context.Courses.ToList();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(StudentCourse sc)
        {
            if (ModelState.IsValid)
            {
                _context.StudentCourses.Add(sc);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Students = _context.Students.ToList();
            ViewBag.Courses = _context.Courses.ToList();
            return View(sc);
        }
        public IActionResult Edit(int studentSSN, int courseNum)
        {
            var sc = _context.StudentCourses.Find(studentSSN, courseNum);
            if (sc == null) return NotFound();

            ViewBag.Students = _context.Students.ToList();
            ViewBag.Courses = _context.Courses.ToList();
            return View(sc);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int studentSSN, int courseNum, StudentCourse sc)
        {
            if (studentSSN != sc.StudentSSN || courseNum != sc.CourseNum) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(sc);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Students = _context.Students.ToList();
            ViewBag.Courses = _context.Courses.ToList();
            return View(sc);
        }
        public IActionResult Delete(int studentSSN, int courseNum)
        {
            var sc = _context.StudentCourses
                .Include(s => s.Student)
                .Include(c => c.Course)
                .FirstOrDefault(e => e.StudentSSN == studentSSN && e.CourseNum == courseNum);

            if (sc == null) return NotFound();

            return View(sc);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int studentSSN, int courseNum)
        {
            var sc = _context.StudentCourses.Find(studentSSN, courseNum);
            if (sc == null) return NotFound();

            _context.StudentCourses.Remove(sc);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
