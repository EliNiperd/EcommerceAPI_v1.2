namespace EcommerceAPI.Application.DTOs
{
    //DTO para respuesta de error consistente. Propiedades: StatusCode, Mensaje, Timestamp, TraceId
    public class ErrorResponseDTO
    {
        public int StatusCode { get; set; }
        public required string Mensaje { get; set; }
        public DateTime Timestamp { get; set; }
        public required string TraceId { get; set; }
    }

    

}
