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

    }
}
