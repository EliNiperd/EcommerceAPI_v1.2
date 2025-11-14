namespace EcommerceAPI.Application.DTOs
{
    public class PedidoDTO
    {
        public int PedidoId { get; set; }
        public int ClienteId { get; set; }

        public DateTime FechaPedido { get; set; }
        public decimal Total { get; set; }
        public required string Estado { get; set; }
        public ClienteSumarioDTO Cliente { get; set; }
        public ICollection<DetallesPedidoDTO> DetallesPedidos { get; set; }
        // No incluimos detalles del cliente para evitar sobrecarga de datos
    }

    public class ClienteSumarioDTO
    {
        public int ClienteId { get; set; }
        public required string Nombre { get; set; }
        public required string Email { get; set; }
    }

    public class DetallesPedidoDTO
    {
        public int DetallesPedidoId { get; set; }
        public int PedidoId { get; set; }
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public ProductoSumarioDTO Producto { get; set; }
    }

    public class  CrearPedidoDTO
    {
        public int ClienteId { get; set; }
        public ICollection<CrearDetallesPedidoDTO> DetallesPedidos { get; set; }
    }

    public class CrearDetallesPedidoDTO
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
    }
}
