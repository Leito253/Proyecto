using Microsoft.AspNetCore.Http;

namespace Libribook.DTOs;

public class LibroCreateUpdateDTO
{
    public int? Id { get; set; }
    public string? Titulo { get; set; }
    public string? Autor { get; set; }
    public int? CategoriaId { get; set; }
    public string? Descripcion { get; set; }
    public int? AñoPublicacion { get; set; }
    public string? ISBN { get; set; }
    public string? Idioma { get; set; }
    public int? NumeroPaginas { get; set; }
    public bool? Disponible { get; set; }

    // Archivos
    public IFormFile? Portada { get; set; }
    public IFormFile? Pdf { get; set; }
}
