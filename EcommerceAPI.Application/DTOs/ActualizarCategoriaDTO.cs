namespace EcommerceAPI.Application.DTOs
{
    public class ActualizarCategoriaDTO
    {

        // Nota: No incluimos CategoriaId porque ya se obtiene de la URL
        public required string Nombre { get; set; }
        public required string Descripcion { get; set; }
    }
}
