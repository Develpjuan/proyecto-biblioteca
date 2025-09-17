using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaBiblioteca.Server.Custom;
using SistemaBiblioteca.Server.Data;
using SistemaBiblioteca.Server.Models;

namespace SistemaBiblioteca.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibrosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LibrosController(AppDbContext context)
        {
            _context = context;
        }

        // Ruta para registrar libros
        [HttpPost]
        [Route("RegistroLibro")]
        public async Task<IActionResult> RegistroLibro(Libro libro)
        {
            await _context.Libros.AddAsync(libro);
            await _context.SaveChangesAsync();

            return StatusCode(StatusCodes.Status200OK, new { isSuccess = true, result = "Libro registrado" });
        }

        // Ruta para ver todos los libros
        [HttpGet]
        [Route("VerLibros")]
        public async Task<IActionResult> ObtenerLibros([FromQuery] bool ? disponible = null)
        {
            try
            {
                var query = _context.Libros.AsQueryable();

                if (disponible.HasValue)
                {
                    query = query.Where(x => x.Disponible == disponible.Value);
                }

                // var libros = await _context.Libros.ToListAsync();
                var libros = await query.ToListAsync();

                if (libros == null || libros?.Count == 0)
                    return StatusCode(StatusCodes.Status200OK, new { isSuccess = false, Result = "", Message = "No se encontraron libros" });

                return StatusCode(StatusCodes.Status200OK, new { isSuccess = true, Result = libros });
            } catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { isSuccess = false, Result = "", Message = "Error interno en el servidor", Error = ex.Message });
            }
        }

        // Ruta para editar los libros
        [HttpPut]
        [Route("EditarLibro")]
        public async Task<IActionResult> EditarLibro(int id, Libro libro)
        {
            // Validar que el modelo sea valido
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var libroExistente = await _context.Libros.FindAsync(id);

            Console.WriteLine(libroExistente);

            if (libroExistente == null) return NotFound($"Libro no encontrado con id {id}");

            libroExistente.Titulo = libro.Titulo;
            libroExistente.Autor = libro.Autor;
            libroExistente.ISBN = libro.ISBN;
            libroExistente.Disponible = libro.Disponible;

            try
            {
                await _context.SaveChangesAsync();
                return StatusCode(StatusCodes.Status200OK, new { isSuccess = true, Result = "Libro actualizado" });
            } catch (Exception ex)
            {
                return StatusCode(500, "Error al actualizar el usuario");
            }
        }
    }
}
