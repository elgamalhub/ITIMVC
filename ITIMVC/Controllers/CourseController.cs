using ITIMVC.IRepo;
using ITIMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ITIMVC.Controllers
{
    [Authorize]
    public class CoursesController : Controller
    {
        //AppDbContext _context = new AppDbContext();
        private readonly ICourseRepo _courseRepo;
        public CoursesController(ICourseRepo courseRepo)
        {
            _courseRepo = courseRepo;
        }
        public IActionResult Index()
        {
            var courses = _courseRepo.GetAll(); //_context.Courses.ToList();
            return View(courses);
        }
        public IActionResult Details(int id)
        {
            var course = _courseRepo.Get(c => c.Num == id); //_context.Courses.FirstOrDefault(c => c.Num == id);
            if (course == null) return NotFound();
            return View(course);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Course course)
        {
            if (ModelState.IsValid)
            {
                _courseRepo.Add(course);
                _courseRepo.Save();
                //_context.Courses.Add(course);
                //_context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(course);
        }
        public IActionResult Edit(int id)
        {
            var course = _courseRepo.Get(c => c.Num == id); //_context.Courses.Find(id);
            if (course == null) return NotFound();
            return View(course);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Course course)
        {
            if (id != course.Num) return NotFound();

            if (ModelState.IsValid)
            {
                _courseRepo.Update(course);
                _courseRepo.Save();
                //_context.Update(course);
                //_context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(course);
        }
        public IActionResult Delete(int id)
        {
            var course = _courseRepo.Get(c => c.Num == id); //_context.Courses.Find(id);
            if (course == null) return NotFound();
            return View(course);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var course = _courseRepo.Get(c => c.Num == id); //_context.Courses.Find(id);
            if (course == null) return NotFound();

            _courseRepo.Delete(course);
            _courseRepo.Save();
            //_context.Courses.Remove(course);
            //_context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult ValidateUniqueName(string name, int num)
        {
            var exists = _courseRepo.GetAll() //_context.Courses
                .Any(c => c.Name == name && c.Num != num);

            return Json(!exists);
        }
        public IActionResult ValidateMinDegree(int minDegree, int degree)
        {
            return Json(minDegree <= degree);
        }
    }
}
