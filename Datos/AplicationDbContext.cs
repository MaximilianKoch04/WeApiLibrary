using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using primerWeb.Entities;


namespace primerWeb.Datos
{
    public class AplicationDbContext : DbContext
    {
        public AplicationDbContext(DbContextOptions options) : base(options)
        {
            

        }

        public DbSet<Autor> Autores {get;set;}
        public DbSet<Libro> Libros {get;set;}
    }
}
