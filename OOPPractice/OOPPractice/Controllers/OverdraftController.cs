using Microsoft.AspNetCore.Mvc;
using OOPPractice.Models;

namespace OOPPractice.Controllers
{
    public class OverdraftController : Controller
    {
        private readonly IAccountService _service;

        public OverdraftController(IAccountService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var account = new CurrentAccount(1, "Rahul", 5000, 2000);

            ViewBag.Account = account;
            return View();
        }

        [HttpPost]
        public IActionResult Withdraw(decimal amount)
        {
            var account = new CurrentAccount(1, "Rahul", 5000, 2000);

            try
            {
                _service.Withdraw(account, amount);
                ViewBag.Message = "Withdrawal successful!";
            }
            catch (OverdraftLimitException ex)
            {
                ViewBag.Message = ex.Message;
            }

            ViewBag.Account = account;
            return View("Index");
        }
    }
}