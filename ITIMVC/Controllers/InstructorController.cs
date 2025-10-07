using ITIMVC.IRepo;
using ITIMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ITIMVC.Controllers
{
    [Authorize]
    public class InstructorController : Controller
    {
        //AppDbContext db = new AppDbContext();
        private readonly IInstructorRepo _instructorRepo;
        private readonly IDepartmentRepo _deptRepo;

        public InstructorController(IInstructorRepo instructorRepo, IDepartmentRepo deptRepo)
        {
            _instructorRepo = instructorRepo;
            _deptRepo = deptRepo;
        }
        public IActionResult Index()
        {
            var instructors = _instructorRepo.GetAll(i => i.Department); //db.Instructors.Include(i=>i.Department).ToList();
            return View(instructors);
        }
        public IActionResult GetOne(int id)
        {
            var instructor = _instructorRepo.Get(i => i.Ssn == id, i => i.Department); //db.Instructors.Include(i=>i.Department).FirstOrDefault(i=>i.Ssn==id);
            return View(instructor);
        }
        public IActionResult Add()
        {
            ViewBag.Departments = _deptRepo.GetAll(); //db.Departments.ToList();
            return View();
        }
        [HttpPost]
        public IActionResult Create(Instructor instructor)
        {
            if (ModelState.IsValid)
            {
                _instructorRepo.Add(instructor);
                _instructorRepo.Save();
                //db.Instructors.Add(instructor);
                //db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.Departments = _deptRepo.GetAll(); //db.Departments.ToList();
            return View(instructor);
        }
        public IActionResult Edit(int id)
        {
            var instructor = _instructorRepo.Get(i => i.Ssn == id, i => i.Department); //db.Instructors.Include(i => i.Department).FirstOrDefault(i => i.Ssn == id);
            ViewBag.Departments = _deptRepo.GetAll(); //db.Departments.ToList();
            return View(instructor);
        }
        [HttpPost]
        public IActionResult Edit(Instructor instructor)
        {
            if (ModelState.IsValid)
            {
                _instructorRepo.Update(instructor);
                _instructorRepo.Save();
                //db.Instructors.Update(instructor);
                //db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(instructor);
        }
        public IActionResult ConfirmDelete(int id)
        {
            var instructor = _instructorRepo.Get(i => i.Ssn == id); //db.Instructors.Find(id);
            return View(instructor);
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var instructor = _instructorRepo.Get(i => i.Ssn == id); //db.Instructors.Find(id);
            if (instructor != null)
            {
                _instructorRepo.Delete(instructor);
                _instructorRepo.Save();
                //db.Instructors.Remove(instructor);
                //db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

    }
}
