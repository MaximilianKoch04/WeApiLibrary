using System.ComponentModel.DataAnnotations;

public class  ValiPrimeraLetra:ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if(value == null || string.IsNullOrEmpty(value.ToString()))
        {
            return ValidationResult.Success;
        }

        var valueString = value.ToString()!;
        var primeraLetra = valueString![0].ToString();

        if(primeraLetra != primeraLetra.ToUpper())
        {
            return new ValidationResult("La primera letra debe ser mayuscula");
        }

        return ValidationResult.Success;
        
    }
}