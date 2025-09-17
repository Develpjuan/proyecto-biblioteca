using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaBiblioteca.Server.Custom;
using SistemaBiblioteca.Server.Data;
using SistemaBiblioteca.Server.Models;
using SistemaBiblioteca.Server.Models.DTOs;

namespace SistemaBiblioteca.Server.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly Utilidades _utilidades;

        public UsuariosController(AppDbContext context, Utilidades utilidades)
        {
            _context = context;
            _utilidades = utilidades;
        }


        // Ruta para logiin
        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login(Login login)
        {
            var usuarioEncontrado = await _context.Usuarios.Where(u => u.Email == login.Email && u.Password == login.Password).FirstOrDefaultAsync();

            if (usuarioEncontrado == null)
                return StatusCode(StatusCodes.Status200OK, new { isSuccess = false, token = "" });
            else
                return StatusCode(StatusCodes.Status200OK, new { isSuccess = true, token = _utilidades.generarJwt(usuarioEncontrado) });
        }

        [HttpPost]
        [Route("Registro")]
        public async Task<IActionResult>Registro(Usuario usuario)
        {
            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();

            return Ok();
        }

        //[HttpPut]
        [HttpPut]
        [Authorize(Roles = "Administrador")]
        [Route("Editar/{id}")]
        public async Task<IActionResult>EditarUsuario(int id, Usuario usuario)
        {
            // Validar que el modelo sea valido
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var usuarioExistente = await _context.Usuarios.FindAsync(id);

            if (usuarioExistente == null) return NotFound($"Usuario con id {id} no existe");

            usuarioExistente.Nombre = usuario.Nombre;
            usuarioExistente.Apellido = usuario.Apellido;
            usuarioExistente.Documento = usuario.Documento;
            usuarioExistente.Email = usuario.Email;
            usuarioExistente.Password = usuario.Password;

            try
            {
                await _context.SaveChangesAsync();

                //return Ok("Usuario actualizado");
                return StatusCode(StatusCodes.Status200OK, new { isSuccess = true, Result = "Usuario actualizado" });
            } catch (Exception ex)
            {
                return StatusCode(500, "Error al actualizar el usuario");
            }
            
        }

        [HttpDelete]
        [Authorize]
        [Route("Eliminar")]
        public async Task<IActionResult>EliminarUsuario(int id)
        {
            // Validar que el modelo sea valido
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var usuarioBorrado = await _context.Usuarios.FindAsync(id);

            if (usuarioBorrado == null) return NotFound($"Usuario con id {id} no existe");

            try
            {
                _context.Usuarios.Remove(usuarioBorrado);
                await _context.SaveChangesAsync();
                return Ok("Usuario Borrado");
            } catch (Exception ex)
            {
                return StatusCode(500, "Error al borrar el usuario");
            }


        }

    }
}
