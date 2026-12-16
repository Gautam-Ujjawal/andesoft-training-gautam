namespace OOPPractice.Models
{
    public class OverdraftLimitException : Exception
    {
        public OverdraftLimitException(string message) : base(message)
        {
        }
    }
}