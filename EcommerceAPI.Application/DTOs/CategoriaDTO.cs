namespace EcommerceAPI.Application.DTOs
{
    public class CategoriaDTO
    {
        public int CategoriaId { get; set; }
        public required string Nombre { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }

        // Lista de productos sin volver a cargar sus categorías
        public ICollection<ProductoSumarioDTO> Productos { get; set; }
    }

    public class ProductoSumarioDTO
    {
        public int ProductoId { get; set; }
        public required string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }
}
