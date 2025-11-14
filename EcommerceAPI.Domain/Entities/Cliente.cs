namespace EcommerceAPI.Domain.Entities
{
    public class Cliente
    {
        public int ClienteId { get; set; }
        public required string Nombre { get; set; }
        public required string Email { get; set; }
        public required string Telefono { get; set; }
        public required string Direccion { get; set; }
        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
        // Relación
        public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
    }
}
