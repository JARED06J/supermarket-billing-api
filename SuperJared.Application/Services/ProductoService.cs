using SuperJared.Application.DTOs;
using SuperJared.Application.Interfaces.Repositories;
using SuperJared.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace SuperJared.Application.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _repository;
        public ProductoService(IProductoRepository repository)
        {
            _repository = repository;
        }
        public async Task<List<ProductoDto>> ObtenerProductos()
        {
            return await _repository.ObtenerProductos();
        }

        public async Task<ProductoDto> CrearProductos(ProductoDto producto)
        {
            if (producto == null)
            {
                throw new ArgumentException("El producto no puede ser nulo");
            }
            if (string.IsNullOrEmpty(producto.Nombre) ||
                string.IsNullOrEmpty(producto.Descripcion) ||
                string.IsNullOrEmpty(producto.Marca) ||
                string.IsNullOrEmpty(producto.Peso))
            {
                throw new ArgumentException("Todos los campos son obligatorios.");
            }

            if (producto.Precio <= 0)
            {
                throw new ArgumentException("El precio debe ser mayor a 0.");
            }
            var subcategoriaexistente = await _repository.SubCategoriaExistente(producto.IdSubCategoria);
            if (!subcategoriaexistente)
            {
                throw new ArgumentException("No existe la subcategoria indicada.");
            }

            var existe = await _repository.NombreExistente(producto.Nombre);
            if (existe)
            {
                throw new InvalidOperationException("Ya existe un producto con ese nombre");
            }

            var estadoexistente = await _repository.EstadoValido(producto.IdEstado);
            if (!estadoexistente)
            {
                throw new ArgumentException("No se puede asignar un estado inexistente.");
            }

            return await _repository.CrearProductos(producto);
        }
    }
}
