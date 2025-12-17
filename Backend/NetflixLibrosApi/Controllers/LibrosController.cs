using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using NetflixLibrosApi.Data;
using Libribook.Modelos.Entidades;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;
using Libribook.DTOs;

namespace Libribook.Controladores;

[ApiController]
[Route("api/[controller]")]
public class LibrosController : ControllerBase
{
    private readonly NetflixLibrosContext _context;
    private readonly IWebHostEnvironment _env;

    public LibrosController(NetflixLibrosContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Libro>>> ObtenerLibros()
    {
        var libros = await _context.Libros.ToListAsync();
        return Ok(libros);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CrearLibro([FromForm] LibroCreateUpdateDTO dto)
    {
        var libro = new Libro
        {
            Titulo = dto.Titulo ?? string.Empty,
            Autor = dto.Autor ?? string.Empty,
            Descripcion = dto.Descripcion,
            CategoriaId = dto.CategoriaId ?? 0,
            AñoPublicacion = dto.AñoPublicacion,
            ISBN = dto.ISBN,
            Idioma = dto.Idioma,
            NumeroPaginas = dto.NumeroPaginas,
            Disponible = dto.Disponible ?? true
        };

        // Guardar archivos si vienen
        if (dto.Portada != null)
        {
            libro.UrlPortada = await SaveFile(dto.Portada, "Portadas");
        }
        if (dto.Pdf != null)
        {
            libro.UrlPdf = await SaveFile(dto.Pdf, "PDFS");
        }

        _context.Libros.Add(libro);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(ObtenerLibro), new { id = libro.Id }, libro);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ActualizarLibro(int id, [FromForm] LibroCreateUpdateDTO dto)
    {
        var existente = await _context.Libros.FindAsync(id);
        if (existente == null) return NotFound();

        existente.Titulo = dto.Titulo ?? existente.Titulo;
        existente.Autor = dto.Autor ?? existente.Autor;
        existente.Descripcion = dto.Descripcion ?? existente.Descripcion;
        existente.CategoriaId = dto.CategoriaId ?? existente.CategoriaId;
        existente.AñoPublicacion = dto.AñoPublicacion ?? existente.AñoPublicacion;
        existente.ISBN = dto.ISBN ?? existente.ISBN;
        existente.Idioma = dto.Idioma ?? existente.Idioma;
        existente.NumeroPaginas = dto.NumeroPaginas ?? existente.NumeroPaginas;
        existente.Disponible = dto.Disponible ?? existente.Disponible;

        if (dto.Portada != null)
        {
            existente.UrlPortada = await SaveFile(dto.Portada, "Portadas");
        }
        if (dto.Pdf != null)
        {
            existente.UrlPdf = await SaveFile(dto.Pdf, "PDFS");
        }

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> EliminarLibro(int id)
    {
        var libro = await _context.Libros.FindAsync(id);
        if (libro == null) return NotFound();

        // Soft-delete: marcar no disponible y guardar metadata
        libro.Disponible = false;
        libro.EliminadoEn = DateTime.UtcNow;
        // intentar obtener usuario
        var usuario = User?.Identity?.Name ?? "Unknown";
        libro.EliminadoPor = usuario;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Libro>> ObtenerLibro(int id)
    {
        var libro = await _context.Libros.FindAsync(id);
        if (libro == null) return NotFound();
        return Ok(libro);
    }

    [HttpGet("buscar")]
    public async Task<IActionResult> Buscar([FromQuery] string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return BadRequest("Debe ingresar un texto de búsqueda.");

        var resultados = await _context.Libros
            .Where(l =>
                l.Titulo.Contains(query) ||
                l.Autor.Contains(query) ||
                l.Descripcion.Contains(query))
            .Select(l => new
            {
                l.Id,
                l.Titulo,
                l.Autor,
                l.UrlPortada,
                l.UrlPdf,
                l.Descripcion,
                l.CategoriaId
            })
            .ToListAsync();

        return Ok(resultados);
    }

    private async Task<string> SaveFile(IFormFile file, string folder)
    {
        var archivosPath = Path.Combine(_env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot"), "Archivos", folder);
        if (!Directory.Exists(archivosPath)) Directory.CreateDirectory(archivosPath);
        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
        var filePath = Path.Combine(archivosPath, fileName);
        using (var stream = System.IO.File.Create(filePath))
        {
            await file.CopyToAsync(stream);
        }
        // devolver ruta relativa para el cliente
        return $"/Archivos/{folder}/{fileName}";
    }
}
