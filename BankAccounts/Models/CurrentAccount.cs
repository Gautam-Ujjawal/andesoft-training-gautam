namespace BankAccounts.Models
{
    public class CurrentAccount : Account
    {
        public decimal OverdraftLimit { get; set; }

        public CurrentAccount(int id, string owner, decimal balance, decimal overdraftLimit)
            : base(id, owner, balance)
        {

            OverdraftLimit = overdraftLimit;
        }

        public override void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new Exception("Amount must be greater than zero");

            if (amount > _balance + OverdraftLimit)
                throw new Exception("Overdraft limit exceeded");

            _balance -= amount;
        }

    }
}
