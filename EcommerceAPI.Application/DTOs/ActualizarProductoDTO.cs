namespace EcommerceAPI.Application.DTOs
{
    public class ActualizarProductoDTO
    {
        // Nota: No incluimos ProductId porque ya se obtiene de la URL
        public required string Nombre { get; set; }
        public required string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public int CategoriaId { get; set; }
        
    }
}
