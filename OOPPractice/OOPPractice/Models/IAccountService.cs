namespace OOPPractice.Models
{
    public interface IAccountService
    {
        void Withdraw(CurrentAccount account, decimal amount);
    }
}