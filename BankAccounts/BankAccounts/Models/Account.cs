namespace BankAccounts.Models
{
    public abstract class Account
    {
        public int ID { get; set; }


        public string Owner { get; set; }

        protected decimal _balance;

        public Account(int id, string owner, decimal balance)
        {
            ID = id;
            Owner = owner;
            _balance = balance;
        }
    }
}
