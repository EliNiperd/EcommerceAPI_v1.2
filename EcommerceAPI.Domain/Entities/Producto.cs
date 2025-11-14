using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceAPI.Domain.Entities
{
    public class Producto
    {
        public int ProductoId { get; set; }
        public required string Nombre { get; set; }
        public required string Descripcion { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public int CategoriaId { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        // Clave foránea

        // Relación
        public Categoria? Categoria { get; set; } = null;
        public ICollection<DetallesPedido> DetallesPedidos { get; set; } = new List<DetallesPedido>();
    }
}
