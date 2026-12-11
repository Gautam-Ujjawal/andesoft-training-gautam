namespace CSharpBasics.Models;

public class TaxInput
{
    [Required]
    [Range(1, 1000000)]
    public decimal Amount { get; set; }

    [Required]
    [Range(1, 100)]
    public decimal Rate { get; set; }
}
