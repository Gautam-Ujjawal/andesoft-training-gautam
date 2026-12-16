namespace BankAccounts.Models
{
    public class SavingsAccount : Account
    {
        protected decimal InterestRate { get; set; }

        public SavingsAccount(int id, string owner, decimal balance, decimal interestRate)
            : base(id , owner,balance)
        {
            
            InterestRate = interestRate;
        }
    }
}
