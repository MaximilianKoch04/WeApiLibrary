using System.ComponentModel.DataAnnotations;

namespace primerWeb.Entities
{
    public class Autor : IValidatableObject 
    {
        public int Id {get;set;}

        [Required]
        
        [StringLength(15, ErrorMessage = "Te pasaste")]
        public required string Nombre {get;set;}

        public List<Libro> Libros {get;set;} = new List<Libro>();

        public IEnumerable<ValidationResult>  Validate(ValidationContext validationContext)
        {
            if (!string.IsNullOrEmpty(Nombre))
            {
                var PrimeraLetra = Nombre[0].ToString();

               if (PrimeraLetra != PrimeraLetra.ToUpper())
                {
                    yield return new ValidationResult(
                        "La primera letra debe ser mayúscula",
                        new[] { nameof(Nombre) } 
                    );
                }
            
            }
        }

        
    }
}