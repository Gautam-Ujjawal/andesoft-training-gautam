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

        public override void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new Exception("Amount must be greater than zero");

            if (amount > _balance)
                throw new Exception("Insufficient balance");

            _balance -= amount;
        }
    }
}
