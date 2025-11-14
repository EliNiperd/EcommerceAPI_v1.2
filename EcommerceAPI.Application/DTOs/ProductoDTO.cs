namespace EcommerceAPI.Application.DTOs
{
    public class ProductoDTO
    {
        public int ProductoId { get; set; }
        public required string Nombre { get; set; }
        public required string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public int CategoriaId { get; set; }
        public DateTime FechaCreacion { get; set; }

        // NO incluimos Categoria completa para evitar sobrecarga de datos
        public CategoriaSumarioDTO Categoria { get; set; }
    }

    public class CategoriaSumarioDTO
    {
        public int CategoriaId { get; set; }
        public required string Nombre { get; set; }
        public required string Descripcion { get; set; }
    }
}
