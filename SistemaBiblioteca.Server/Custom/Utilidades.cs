using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SistemaBiblioteca.Server.Data;
using SistemaBiblioteca.Server.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBiblioteca.Server.Custom
{
    public class Utilidades
    {
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _context;

        public Utilidades(IConfiguration configuration, AppDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        public async Task<string> generarJwt(Usuario modelo)
        {
            // consultar el rol del usuario
            var rol = await _context.Rols.FindAsync(modelo.Rol);
            string nombreRol = rol?.RolNombre ?? "Usuario";
            // Crear la informacion del usuario para el token
            var userClaims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, modelo.Id.ToString()),
                new Claim(ClaimTypes.Email, modelo.Email!),
                new Claim("documento", modelo.Documento.ToString()),
                new Claim(ClaimTypes.Role, nombreRol),
                new Claim("rolId", modelo.Rol.ToString()),
                new Claim(ClaimTypes.Name, $"{modelo.Nombre} {modelo.Apellido}")
            };

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:key"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);

            // Crear detaller del token
            var jwtConfig = new JwtSecurityToken(
                    claims: userClaims,
                    expires: DateTime.UtcNow.AddMinutes(20),
                    signingCredentials: credentials
                );

            return new JwtSecurityTokenHandler().WriteToken(jwtConfig);
        }
    }
}
