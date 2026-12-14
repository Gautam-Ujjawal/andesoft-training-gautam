
using Microsoft.AspNetCore.Mvc;
using TempConverter.Models;
using TempConverter.Services;

namespace TempConverter.Controllers
{
    public class TemperatureController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CelsiusToFahrenheit(TemperatureInput input)
        {
            ModelState.Remove("Fahrenheit");
            
            if (!ModelState.IsValid)
            {
                return View("Index", input);
            }

            TemperatureCalculator calculator = new TemperatureCalculator();

            decimal result = calculator.CelsiusToFahrenheit(input.Celsius.Value);

            ViewBag.FahrenheitResult = result.ToString("F2");

            return View("Index", input);
        }

        [HttpPost]
        public IActionResult FahrenheitToCelsius(TemperatureInput input)
        {
            ModelState.Remove("Celsius");

            if (!ModelState.IsValid)
            {
                return View("Index", input);
            }

            TemperatureCalculator calculator = new TemperatureCalculator();

            decimal result = calculator.FahrenheitToCelsius(input.Fahrenheit.Value);

            ViewBag.CelsiusResult = result.ToString("F2");

            return View("Index", input);
        }
    }
}
