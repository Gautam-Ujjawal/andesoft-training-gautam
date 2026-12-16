using BankAccounts.Models;

namespace BankAccounts.Services
{
    public interface IAccountService
    {
        List<Account> GetAllAccounts();
        
        void Deposit(int accountId, decimal amount);

        void Withdraw(int accountId, decimal amount);
    }
}
