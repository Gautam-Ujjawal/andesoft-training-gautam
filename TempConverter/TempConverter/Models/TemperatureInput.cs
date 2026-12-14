using System.ComponentModel.DataAnnotations;

namespace TempConverter.Models
{
    public class TemperatureInput
    {
        [Required(ErrorMessage = "Please enter Celsius temperature.")]
        [Range(-273.15, 100000, ErrorMessage = "Temperature cannot be below -273.15°C.")]
        public decimal? Celsius {  get; set; }

        [Required(ErrorMessage = "Please enter Celsius temperature.")]
        [Range(-459.67, 100000, ErrorMessage = "Temperature cannot be below -459.67°F.")]
        public decimal? Fahrenheit { get; set;}
    }
}
