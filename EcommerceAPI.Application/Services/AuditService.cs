
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace EcommerceAPI.Application.Services
{
    public interface IAuditService
    {
        Task LogOperacion(string operacion, string entidad, int entidadId, string detalles);
    }

    public class AuditService : IAuditService
    {
        private readonly ILogger<AuditService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuditService(
            ILogger<AuditService> logger,
            IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task LogOperacion(string operacion, string entidad, int entidadId, string detalles)
        {
            var usuarioEmail = _httpContextAccessor.HttpContext?.User
                .FindFirst(ClaimTypes.Email)?.Value ?? "Sistema";

            _logger.LogInformation(
                "Auditoría: {Operacion} en {Entidad} ID={EntidadId} por {Usuario}. Detalles: {Detalles}",
                operacion, entidad, entidadId, usuarioEmail, detalles);
        }
    }
}
