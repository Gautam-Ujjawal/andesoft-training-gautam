using BankAccounts.Models;
using System.Collections.Generic;
using System.Linq;

namespace BankAccounts.Services
{
    public class AccountService : IAccountService
    {
        private static List<Account> accounts = new List<Account>();

        public AccountService()
        {
            if (accounts.Count == 0)
            {
                accounts.Add(new SavingsAccount(1, "Rahul", 25000, 5));
                accounts.Add(new CurrentAccount(2, "Priya", 40000, 10000));
            }
        }

        public List<Account> GetAllAccounts()
        {
            return accounts;
        }

        public void Deposit(int accountId, decimal amount)
        {
            var account = accounts.FirstOrDefault(a => a.Id == accountId);

            if (account == null)
                throw new Exception("Account not found");

            account.Deposit(amount);
        }

        public void Withdraw(int accountId, decimal amount)
        {
            var account = accounts.FirstOrDefault(a => a.Id == accountId);

            if (account == null)
                throw new Exception("Account not found");

            account.Withdraw(amount);
        }
    }
}