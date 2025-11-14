using EcommerceAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcommerceAPI.Domain.Interfaces
{
    public interface ICategoriaRepository
    {
        Task<Categoria?> ObtenerPorIdAsync(int categoriaId);
        Task<IEnumerable<Categoria>> ObtenerTodosAsync();
        Task AgregarAsync(Categoria categoria);
        Task ActualizarAsync(Categoria categoria);
        Task EliminarAsync(int id);
        Task<bool> GuardarCambiosAsync();
    }
}
