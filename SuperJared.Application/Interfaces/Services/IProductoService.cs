using SuperJared.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperJared.Application.Interfaces.Services
{
    public interface IProductoService
    {
        Task<List<ProductoDto>> ObtenerProductos();
        Task<ProductoDto> CrearProductos(ProductoDto producto);
    }
}
