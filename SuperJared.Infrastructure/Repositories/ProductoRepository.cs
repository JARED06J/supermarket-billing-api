using Microsoft.EntityFrameworkCore;
using SuperJared.Application.DTOs;
using SuperJared.Application.Interfaces.Repositories;
using SuperJared.Infrastructure.Data.Context;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperJared.Infrastructure.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly AppDbContext _context;

        public ProductoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductoDto>> ObtenerProductos()
        {
            return await _context.Productos.Select(p => new ProductoDto
            {
                Id = p.IdProducto,
                Nombre = p.Nombre,
                Precio = p.Precio
            }).ToListAsync();
        }

        public async Task<ProductoDto> CrearProductos(ProductoDto producto)
        {
            
        }

        public async Task<bool> NombreExistente(string nombre)
        {
            return await _context.Productos.AnyAsync(p => p.Nombre == nombre);
        }
    }
}
