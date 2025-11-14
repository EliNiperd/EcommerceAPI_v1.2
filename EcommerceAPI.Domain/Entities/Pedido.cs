using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceAPI.Domain.Entities
{
    public class Pedido
    {
        public int PedidoId { get; set; }
        public int ClienteId { get; set; }
        public DateTime FechaPedido { get; set; } = DateTime.UtcNow;
        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }
        public string Estado { get; set; } = "Pendiente"; // Pendiente, Enviado, Entregado, Cancelado

        // Clave foránea
        // Relación
        public Cliente Cliente { get; set; }
        public ICollection<DetallesPedido> DetallesPedidos { get; set; } = new List<DetallesPedido>();
    }
}
