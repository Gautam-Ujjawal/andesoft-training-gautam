namespace StudentGrades.Models
{
    public class InvalidMarkException : Exception
    {
        public InvalidMarkException(string message)
            : base(message)
        {
        }
    }
}