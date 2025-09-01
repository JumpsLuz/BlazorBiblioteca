using Microsoft.EntityFrameworkCore;
using BlazorBiblioteca.Shared;

namespace BlazorBiblioteca.Context
{
    public class LibroDBContext : DbContext
    {
        public LibroDBContext(DbContextOptions<LibroDBContext> options) : base(options) { }
    
        protected override void OnModelCreating(ModelBuilder modelBuilder) {}

        public DbSet<Libro> Libros { get; set; }

    }
}
