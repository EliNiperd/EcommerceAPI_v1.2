// ✅ CORRECTO - Application/Services/AuthService.cs
using EcommerceAPI.Domain.Interfaces;        // ← Solo la interfaz
using EcommerceAPI.Domain.Entities;
using EcommerceAPI.Application.DTOs;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;

namespace EcommerceAPI.Application.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDTO?> RegistrarUsuario(RegistroDTO registroDTO);
        Task<AuthResponseDTO?> Login(LoginDTO loginDTO);
        Task<UsuarioDTO?> ObtenerUsuarioPorId(int usuarioId);
    }

    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _usuarioRepository;  // ← Inyectado
        private readonly JwtSettings _jwtSettings;
        private readonly ILogger<AuthService> _logger;

        // ✅ INYECCIÓN de repositorio, NO EcommerceContext
        public AuthService(
            IUsuarioRepository usuarioRepository,
            IOptions<JwtSettings> jwtSettings,
            ILogger<AuthService> logger)
        {
            _usuarioRepository = usuarioRepository;
            _jwtSettings = jwtSettings.Value;
            _logger = logger;
        }

        public async Task<AuthResponseDTO?> RegistrarUsuario(RegistroDTO registroDTO)
        {
            // Validar si el email ya existe
            var usuarioExistente = await _usuarioRepository.ObtenerPorEmailAsync(registroDTO.Email);
            if (usuarioExistente != null)
            {
                _logger.LogWarning("Intento de registro con email duplicado: {Email}", registroDTO.Email);
                return null;
            }

            // Crear usuario
            var usuario = new Usuario
            {
                NombreUsuario = registroDTO.NombreUsuario,
                Email = registroDTO.Email,
                PasswordHash = HashPassword(registroDTO.Password),
                Rol = registroDTO.Rol,
                FechaRegistro = DateTime.UtcNow,
                Activo = true
            };

            await _usuarioRepository.AgregarAsync(usuario);
            await _usuarioRepository.GuardarCambiosAsync();

            _logger.LogInformation("Usuario registrado exitosamente: {Email}", usuario.Email);

            var token = GenerarToken(usuario);
            return new AuthResponseDTO
            {
                Token = token,
                NombreUsuario = usuario.NombreUsuario,
                Email = usuario.Email,
                Rol = usuario.Rol,
                Expiracion = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes)
            };
        }

        public async Task<AuthResponseDTO?> Login(LoginDTO loginDTO)
        {
            _logger.LogInformation("Intento de login para email: {Email}", loginDTO.Email);

            // ✅ Usa el repositorio
            var usuario = await _usuarioRepository.ObtenerPorEmailAsync(loginDTO.Email);

            if (usuario == null)
            {
                _logger.LogWarning("Login fallido: usuario no encontrado. Email: {Email}", loginDTO.Email);
                return null;
            }

            if (!VerificarPassword(loginDTO.Password, usuario.PasswordHash))
            {
                _logger.LogWarning("Login fallido: contraseña incorrecta. Email: {Email}", loginDTO.Email);
                return null;
            }

            if (!usuario.Activo)
            {
                _logger.LogWarning("Intento de login con usuario inactivo: {Email}", loginDTO.Email);
                return null;
            }

            _logger.LogInformation("Login exitoso para usuario: {Email} con rol {Rol}", usuario.Email, usuario.Rol);

            var token = GenerarToken(usuario);
            return new AuthResponseDTO
            {
                Token = token,
                NombreUsuario = usuario.NombreUsuario,
                Email = usuario.Email,
                Rol = usuario.Rol,
                Expiracion = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes)
            };
        }

        public async Task<UsuarioDTO?> ObtenerUsuarioPorId(int usuarioId)
        {
            var usuario = await _usuarioRepository.ObtenerPorIdAsync(usuarioId);
            if (usuario == null)
                return null;

            return new UsuarioDTO
            {
                UsuarioId = usuario.UsuarioId,
                NombreUsuario = usuario.NombreUsuario,
                Email = usuario.Email,
                Rol = usuario.Rol,
                FechaRegistro = usuario.FechaRegistro,
                Activo = usuario.Activo
            };
        }

        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
        }

        private bool VerificarPassword(string password, string passwordHash)
        {
            try
            {
                return BCrypt.Net.BCrypt.Verify(password, passwordHash);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verificando contraseña");
                return false;
            }
        }

        private string GenerarToken(Usuario usuario)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.UsuarioId.ToString()),
                new Claim(ClaimTypes.Name, usuario.NombreUsuario),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, usuario.Rol)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
                Issuer = _jwtSettings.Issuer,
                Audience = _jwtSettings.Audience,
                SigningCredentials = creds
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
