namespace OOPPractice.Models
{
    public class AccountService : IAccountService
    {
        public void Withdraw(CurrentAccount account, decimal amount)
        {
            account.Withdraw(amount);
        }
    }
}