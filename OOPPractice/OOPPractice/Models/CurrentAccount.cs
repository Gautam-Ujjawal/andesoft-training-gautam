namespace OOPPractice.Models
{
    public class CurrentAccount
    {
        public int Id { get; set; }
        public string Owner { get; set; }

        private decimal _balance;

        public decimal Balance => _balance;

        public decimal OverdraftLimit { get; set; }

        public CurrentAccount(int id, string owner, decimal balance, decimal overdraftLimit)
        {
            Id = id;
            Owner = owner;
            _balance = balance;
            OverdraftLimit = overdraftLimit;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new Exception("Amount must be greater than zero.");

            if (_balance - amount < -OverdraftLimit)
                throw new OverdraftLimitException(
                    $"Overdraft limit: ₹{OverdraftLimit}. Attempted withdrawal: ₹{amount}.");

            _balance -= amount;
        }
    }
}