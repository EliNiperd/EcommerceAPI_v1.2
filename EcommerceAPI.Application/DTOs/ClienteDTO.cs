namespace EcommerceAPI.Application.DTOs
{
    public class ClienteDTO
    {
        public int ClienteId { get; set; }
        public required string Nombre { get; set; }
        public required string Email { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
     
    }

    public class ActualizarClienteDTO
    {
        public required string Nombre { get; set; }
        public required string Email { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
    }
}
