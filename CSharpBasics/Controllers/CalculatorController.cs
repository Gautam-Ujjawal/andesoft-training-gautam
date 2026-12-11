using Microsoft.AspNetCore.Mvc;
using CSharpBasics.Models;
using CSharpBasics.Services;

namespace CSharpBasics.Controllers
{
    public class CalculatorController : Controller
    {
        [HttpGet]
        public IActionResult Tax()
        {
            return View();
        }

        [HttpPost]
public IActionResult Tax(TaxInput input)
{
    if (!ModelState.IsValid)
    {
        return View(input);
    }

    TaxCalculator calculator = new TaxCalculator();

    ViewBag.Tax = calculator.CalculateTax(input.Amount, input.Rate);

    return View(input);
}
    }
}