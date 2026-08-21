using System.ComponentModel.DataAnnotations;

namespace primerWeb.Entities
{
    public class Autor
    {
        public int Id {get;set;}

        [Required]
        public required string Nombre {get;set;}

        public List<Libro> Libros {get;set;} = new List<Libro>();

        
    }
}