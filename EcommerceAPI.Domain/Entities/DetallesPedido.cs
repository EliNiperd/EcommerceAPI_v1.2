//using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceAPI.Domain.Entities
{
    public class DetallesPedido
    {
        public int DetallesPedidoId { get; set; }
        public int PedidoId { get; set; }
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecioUnitario { get; set; }
        // Claves foráneas

        // Relaciones
        public Pedido Pedido { get; set; }
        public Producto Producto { get; set; }
    }
}
