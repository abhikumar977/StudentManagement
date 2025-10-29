using Microsoft.AspNetCore.Mvc;
using StudentManagement.Entity;
using StudentManagement.UI.Services;

namespace StudentManagement.UI.Controllers
{
    public class StudentUIController : Controller
    {
        private readonly IStudentService _studentService;


        public StudentUIController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public async Task<IActionResult> Index()
        {
            var students = await _studentService.GetAllStudentsAsync();
            return View(students);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(StudentRequestsEntity model)
        {
            var response = await _studentService.InsertStudentAsync(model);
            if (response != null)
            {
                TempData["SuccessMessage"] = "Student added successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to add student. Please try again.";
            }
            return RedirectToAction("Index");
        }   

        public async Task<IActionResult> ViewStudent(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            return View(student);
        }



        //[HttpGet]
        //public async Task<IActionResult> Edit(int id)
        //{
        //    var student = await _studentService.GetStudentByIdAsync(id);
        //    return View(student);
        //}

        //[HttpPost]
        //public async Task<IActionResult> Edit(StudentRequestEntity model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        await _studentService.UpdateStudentAsync(model);
        //        return RedirectToAction("Index");
        //    }
        //    return View(model);
        //}

        public async Task<IActionResult> Delete(int id)
        {
            await _studentService.DeleteStudentAsync(id);
            return RedirectToAction("Index");
        }
    }
}
