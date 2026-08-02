using System.ComponentModel.DataAnnotations;

namespace Attributes;

public class OddNumbersAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not int intValue) return ValidationResult.Success;
        
        return intValue % 2 == 0 ? new ValidationResult("The number must be odd.") : ValidationResult.Success;
    }
}