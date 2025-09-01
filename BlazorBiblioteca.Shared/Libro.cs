using System.ComponentModel.DataAnnotations;

namespace BlazorBiblioteca.Shared
{
    public class Libro
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre del libro es requerido")]
        public string? NombreLibro { get; set; }
        [Required(ErrorMessage = "El autor es requerido")]
        public string? Autor { get; set; }
        [Required(ErrorMessage = "La cantidad de páginas es requerida")]
        public int NumPaginas { get; set; }
        [Required(ErrorMessage = "La fecha de publicación es requerida")]
        public DateOnly FechaPublicacion { get; set; }
    }
}
