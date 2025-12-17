using System.ComponentModel.DataAnnotations.Schema;

namespace Libribook.Modelos.Entidades;

public class Libro
{
    public int Id { get; set; }
    public required string Titulo { get; set; }
    public required string Autor { get; set; }
    public string? UrlPortada { get; set; }
    public string? UrlPdf { get; set; }
    public string? Descripcion { get; set; }
    public int CategoriaId { get; set; }

    // Campos adicionales usados por el controlador/admin
    public int? AñoPublicacion { get; set; }
    public string? ISBN { get; set; }
    public string? Idioma { get; set; }
    public int? NumeroPaginas { get; set; }
    public bool? Disponible { get; set; } = true;
    // Historial / soft-delete info
    public DateTime? EliminadoEn { get; set; }
    public string? EliminadoPor { get; set; }

    // Propiedad de navegación
    [ForeignKey("CategoriaId")]
    public Categoria Categoria { get; set; } = null!;
}
