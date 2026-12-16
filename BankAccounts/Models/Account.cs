namespace BankAccounts.Models
{
    public abstract class Account
    {
        public int Id { get; set; }

        public string Owner { get; set; }

        protected decimal _balance;

        public decimal Balance => _balance;

        public Account(int id, string owner, decimal balance)
        {
            Id = id;
            Owner = owner;
            _balance = balance;
        }

        public abstract void Withdraw(decimal amount);

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new Exception("Amount must be greater than zero");
            }

            _balance += amount;
        }

        
    }
}
