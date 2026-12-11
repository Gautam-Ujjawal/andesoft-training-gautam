using Microsoft.AspNetCore.Mvc;

namespace CSharpBasics.Controllers
{
    public class CalculatorController : Controller
    {
        
        public IActionResult Tax()
        {
            return View();
        }
    }
}