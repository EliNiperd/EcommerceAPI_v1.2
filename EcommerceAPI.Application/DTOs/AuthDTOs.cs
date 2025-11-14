using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.Application.DTOs
{
    // DTO para el registro de usuarios
    public class RegistroDTO
    {
        [Required(ErrorMessage = "El nombre de usuario es requerido")]
        [MaxLength(100, ErrorMessage = "El nombre de usuario no puede exceder los 100 caracteres")]
        public required string NombreUsuario { get; set; }

        [Required(ErrorMessage = "El correo electrónico es requerido")]
        [EmailAddress(ErrorMessage = "El correo electrónico no es válido")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "La contraseña es requerida")]
        [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
        public required string Password { get; set; }

        public string Rol { get; set; } = "Usuario"; // Valor por defecto
    }

    // DTO para el inicio de sesión de usuarios (login)
        public class LoginDTO
    {
        [Required(ErrorMessage = "El correo electrónico es requerido")]
        [EmailAddress(ErrorMessage = "El correo electrónico no es válido")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "La contraseña es requerida")]
        public required string Password { get; set; }

    }

    // DTO para la respuesta de autenticación respuesta de token JWT
    public class AuthResponseDTO
    {
        public required string Token { get; set; }
        public required string NombreUsuario { get; set; }
        public required string Email { get; set; }
        public required string Rol { get; set; }
        public required DateTime Expiracion { get; set; }
    }

    // DTO para usuario autenticado
    public class UsuarioDTO
    {
        public int UsuarioId { get; set; }
        public required string NombreUsuario { get; set; }
        public required string Email { get; set; }
        public required string Rol { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; }
    }
}
