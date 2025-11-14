namespace EcommerceAPI.Domain.Entities
{
    public class Categoria
    {
        public int CategoriaId { get; set; }
        public required string Nombre { get; set; }
        public required string Descripcion { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        // Relación
        public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    }
}
