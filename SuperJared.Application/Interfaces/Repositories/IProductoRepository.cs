using SuperJared.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperJared.Application.Interfaces.Repositories
{
    public interface IProductoRepository
    {
        Task<List<ProductoDto>> ObtenerProductos();
        Task<ProductoDto> CrearProductos(ProductoDto producto);
        Task<bool> NombreExistente(string nombre);
        Task<bool> SubCategoriaExistente(int id);
        Task<bool> EstadoValido(int id);
    }
}
