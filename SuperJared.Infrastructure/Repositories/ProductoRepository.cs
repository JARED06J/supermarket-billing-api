using Microsoft.EntityFrameworkCore;
using SuperJared.Application.DTOs;
using SuperJared.Application.Interfaces.Repositories;
using SuperJared.Infrastructure.Data.Context;
using SuperJared.Infrastructure.Data.Entities;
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
                Precio = p.Precio,
                CodigoProducto = p.CodigoProducto,
                Descripcion = p.Descripcion,
                Marca = p.Marca,
                Peso = p.Peso
            }).ToListAsync();
        }

        public async Task<ProductoDto> CrearProductos(ProductoDto productoobj)
        {
            var producto = new Producto
            {
                IdSubcategoria = productoobj.IdSubCategoria,
                Nombre = productoobj.Nombre.Trim(),
                Descripcion = productoobj.Descripcion,
                Marca = productoobj.Marca,
                Peso = productoobj.Peso,
                Precio = productoobj.Precio,
                IdEstado = productoobj.IdEstado
            };


            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            var categoria = await _context.SubCategoria.Where(p => p.IdSubCategoria == producto.IdSubcategoria).Select(p=> p.IdCategoria).FirstOrDefaultAsync();
            string codigo = $"P{categoria}-{producto.IdSubcategoria}-{producto.IdProducto}";

            producto.CodigoProducto = codigo;
            
            await _context.SaveChangesAsync();
            productoobj.CodigoProducto = codigo;
            return productoobj;
        }
        public async Task<bool> NombreExistente(string nombre)
        {
            return await _context.Productos.AnyAsync(p => p.Nombre .ToLower() == nombre.ToLower());
        }

        public async Task<bool> SubCategoriaExistente(int id)
        {
            return await _context.SubCategoria.AnyAsync(p => p.IdSubCategoria == id);
        }

        public async Task<bool> EstadoValido(int id)
        {
            return await _context.Estados.AnyAsync(p => p.IdEstado == id);
        }
    }
}
