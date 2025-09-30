using ITIMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ITIMVC.Controllers
{
    public class InstructorController : Controller
    {
        AppDbContext db = new AppDbContext();
        public IActionResult Index()
        {
            var instructors = db.Instructors.Include(i=>i.Department).ToList();
            return View(instructors);
        }
        public IActionResult GetOne(int id)
        {
            var instructor = db.Instructors.Include(i=>i.Department).FirstOrDefault(i=>i.Ssn==id);
            return View(instructor);
        }
        public IActionResult Add()
        {
            ViewBag.Departments = db.Departments.ToList();
            return View();
        }
        [HttpPost]
        public IActionResult Create(Instructor instructor)
        {
            if (ModelState.IsValid)
            {
                db.Instructors.Add(instructor);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Departments = db.Departments.ToList();
            return View(instructor);
        }
        public IActionResult Edit(int id)
        {
            var instructor = db.Instructors.Include(i=>i.Department).FirstOrDefault(i=>i.Ssn==id);
            ViewBag.Departments = db.Departments.ToList();
            return View(instructor);
        }
        [HttpPost]
        public IActionResult Edit(Instructor instructor)
        {
            if (ModelState.IsValid)
            {
                db.Instructors.Update(instructor);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(instructor);
        }
        public IActionResult ConfirmDelete(int id)
        {
            var instructor = db.Instructors.Find(id);
            return View(instructor);
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var instructor = db.Instructors.Find(id);
            if (instructor != null)
            {
                db.Instructors.Remove(instructor);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

    }
}
