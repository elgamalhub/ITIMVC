using ITIMVC.Filters;
using ITIMVC.IRepo;
using ITIMVC.Models;
using ITIMVC.Repo;
using ITIMVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ITIMVC.Controllers
{
    [Authorize]
    public class DepartmentController : Controller
    {
        //AppDbContext db = new AppDbContext();
        private readonly IDepartmentRepo _deptRepo;
        public DepartmentController(IDepartmentRepo deptRepo)
        {
            _deptRepo = deptRepo;
        }
        public IActionResult Index()
        {
            var departmentsVm = _deptRepo.GetAll(d=>d.Students, d => d.Instructors)//db.Departments.Include(d => d.Students).Include(d => d.Instructors)
                                         .Select(d => new DepartmentWithStudentAndInstructorVM
                                            {
                                                Id = d.Id,
                                                Name = d.Name,
                                                Manger = d.Manger,
                                                StudentCount = d.Students.Count,
                                                InstructorCount = d.Instructors.Count,
                                                Students = d.Students.ToList(),
                                                Instructors = d.Instructors.ToList(),
                                                CustomMessage = "Welcome to the " + d.Name + " department"
                                            }).ToList();

            return View(departmentsVm);
        }
        public IActionResult Getone(int id)
        {
            var d = _deptRepo.Get(d => d.Id == id, d => d.Students, d => d.Instructors);//db.Departments.Include(d => d.Students).Include(d => d.Instructors).Where(d => d.Id == id)
            var department = new DepartmentWithStudentAndInstructorVM
            {
                Name = d.Name,
                Manger = d.Manger,
                StudentCount = d.Students.Count,
                InstructorCount = d.Instructors.Count,
                Students = d.Students.ToList(),
                Instructors = d.Instructors.ToList(),
                CustomMessage = "Welcome to the " + d.Name + " department"
            };
            if (department is null)
                return NotFound();
            return View(department);
        }
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        [ValidateDepartmentLocation]
        public IActionResult AddV2(Department department)
        {
            return Ok($"✅ Department {department.Name} added successfully at {department.Location}");
        }
        [HttpPost]
        [ValidateDepartmentLocation]
        public IActionResult Create(Department department)
        {
            if (department is null)
                return View();
            else if (string.IsNullOrEmpty(department.Name) || string.IsNullOrEmpty(department.Manger))
                return View(department);
            _deptRepo.Add(department);
            _deptRepo.Save();
            //db.Departments.Add(department);
            //db.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id)
        {
            var department = _deptRepo.Get(d => d.Id == id); //db.Departments.Find(id);
            if (department is null)
                return NotFound();
            return View(department);
        }
        [HttpPost]
        public IActionResult Edit(Department department)
        {
            if (department is null)
                return View();
            else if (string.IsNullOrEmpty(department.Name) || string.IsNullOrEmpty(department.Manger))
                return View(department);
            _deptRepo.Update(department);
            _deptRepo.Save();
            //db.Update(department);
            //db.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult ConfirmDelete(int id)
        {
            var department = _deptRepo.Get(d => d.Id == id); // db.Departments.Find(id);
            if (department is null)
                return NotFound();
            return View(department);
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var department = _deptRepo.Get(d => d.Id == id); //db.Departments.Find(id);
            if (department is null)
                return NotFound();
            _deptRepo.Delete(department);
            _deptRepo.Save();
            //db.Departments.Remove(department);
            //db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
