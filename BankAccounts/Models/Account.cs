namespace BankAccounts.Models
{
    public class Account
    {
        public int Id { get; set; }

        public string Owner { get; set; }

        protected decimal _balance;

        public Account(int id, string owner, decimal balance)
        {
            Id = id;
            Owner = owner;
            _balance = balance;
        }
    }
}
