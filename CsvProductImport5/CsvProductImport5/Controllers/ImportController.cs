using CsvProductImport5.Services;
using Microsoft.AspNetCore.Mvc;

namespace CsvProductImport5.Controllers
{
    public class ImportController : Controller
    {
        private readonly ImportService _importservice;

        public ImportController(ImportService importservice)
        {
            _importservice = importservice;
        }

        public IActionResult Upload()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                ViewBag.Message = "Please a select a csv file";
                return View();
            }

            if (file.Length > 2 * 1024 * 1024)
            {
                ViewBag.Message = "File size cannot exceed 2 MB.";
                return View();
            }

            if (Path.GetExtension(file.FileName).ToLower() != ".csv")
            {
                ViewBag.Message = "Only CSV files are allowed.";
                return View();
            }


            try
            {
                using var stream = file.OpenReadStream();

                var result = await _importservice.ImportAsync(
                    stream,
                    HttpContext.RequestAborted);

                return View("Summary", result);
            }
            catch (OperationCanceledException)
            {
                return new EmptyResult();
            }

        }
    }
}
