using Microsoft.AspNetCore.Mvc;
using StudentGrades.Services;
using StudentGrades.Models;

namespace StudentGrades.Controllers
{
    public class StudentsController : Controller
    {
        private readonly StudentService _studentService;

        public StudentsController(StudentService studentService)
        {
            _studentService = studentService;
        }

        public IActionResult Index()
        {
            ViewBag.Students = _studentService.GetStudentsWithAverage();
            ViewBag.TopThree = _studentService.GetTopThreeStudents();

            return View();
        }

        [HttpPost]
        public IActionResult AddMark(int studentId, int mark)
        {
            try
            {
                _studentService.AddMark(studentId, mark);
            }
            catch (InvalidMarkException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            ViewBag.Students = _studentService.GetStudentsWithAverage();
            ViewBag.TopThree = _studentService.GetTopThreeStudents();

            return View("Index");
        }
    }
}