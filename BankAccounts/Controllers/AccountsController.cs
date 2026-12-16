using Microsoft.AspNetCore.Mvc;
using BankAccounts.Services;

namespace BankAccounts.Controllers
{
    public class AccountsController : Controller
    {
        private readonly IAccountService _accountService;

        public AccountsController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        public IActionResult Index()
        {
            var accounts = _accountService.GetAllAccounts();

            return View(accounts);
        }

        [HttpPost]
        public IActionResult Deposit(int accountId, decimal amount)
        {
            _accountService.Deposit(accountId, amount);

            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Withdraw(int accountId, decimal amount)
        {
            try
            {
                _accountService.Withdraw(accountId, amount);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Index");
        }

    }
}