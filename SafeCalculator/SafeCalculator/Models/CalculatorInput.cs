using System.ComponentModel.DataAnnotations;

namespace SafeCalculator.Models
{
    public class CalculatorInput
    {
        [Required(ErrorMessage = "Please enter the first number.")]
        public decimal? Number1 { get; set; }

        [Required(ErrorMessage = "Please enter the second number.")]
        public decimal? Number2 { get; set; }
    }
}