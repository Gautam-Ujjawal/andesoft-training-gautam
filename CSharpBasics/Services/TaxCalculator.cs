namespace CSharpBasics.Services
{
    public class TaxCalculator
    {
        public decimal CalculateTax(decimal amount, decimal rate)
        {
            return amount * rate / 100;
        }
    }
}