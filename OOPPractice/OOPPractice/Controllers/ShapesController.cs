using Microsoft.AspNetCore.Mvc;
using OOPPractice.Models;

namespace OOPPractice.Controllers
{
    public class ShapesController : Controller
    {
        public IActionResult Index()
        {
            List<Shape> shapes = new List<Shape>
            {
                new Circle(5),
                new Rectangle(10, 5),
                new Triangle(8, 6)
            };

            return View(shapes);
        }
    }
}