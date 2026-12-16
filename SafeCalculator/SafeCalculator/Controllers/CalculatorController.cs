using Microsoft.AspNetCore.Mvc;
using SafeCalculator.Models;
using SafeCalculator.Services;

namespace SafeCalculator.Controllers
{
    public class CalculatorController : Controller
    {
        private readonly CalculatorService _calculator = new CalculatorService();

        public IActionResult Index()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Calculate(CalculatorInput input, string operation)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", input);
            }

            decimal a = input.Number1.Value;
            decimal b = input.Number2.Value;

            if (operation == "/" && b == 0)
            {
                ModelState.AddModelError("Number2", "Cannot divide by zero.");
                return View("Index", input);
            }

            decimal result;

            switch (operation)
            {
                case "+":
                    result = _calculator.Add(a, b);
                    break;

                case "-":
                    result = _calculator.Subtract(a, b);
                    break;

                case "*":
                    result = _calculator.Multiply(a, b);
                    break;

                case "/":
                    result = _calculator.Divide(a, b);
                    break;

                default:
                    ModelState.AddModelError("", "Invalid operation selected.");
                    return View("Index", input);
            }

            ViewBag.Result = result.ToString("F2");

            return View("Index", input);
        }

    }
}