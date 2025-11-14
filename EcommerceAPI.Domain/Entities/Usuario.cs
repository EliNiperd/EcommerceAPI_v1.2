using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.Domain.Entities
{
    public class Usuario
    {
        public int UsuarioId { get; set; }

        [Required] // se utiliza la validación en tiempo de ejecución
        [MaxLength(100)]
        public required string NombreUsuario { get; set; } // required es utilizado en tiempo de compilación

        [Required]
        [EmailAddress]
        public required string Email { get; set; }

        [Required]
        public required string PasswordHash { get; set; }

        [Required]
        [MaxLength(50)]
        public string Rol { get; set; } = "Usuario"; // Valor por defecto (Admin, Usuario)

        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

        public bool Activo { get; set; } = true;

        // Claims adicionales (JSON serializado)
        public string? ClaimsAdicionales { get; set; }
    }
}
