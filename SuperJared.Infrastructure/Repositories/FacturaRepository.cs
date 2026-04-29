using Microsoft.EntityFrameworkCore;
using SuperJared.Application.DTOs;
using SuperJared.Application.Interfaces.Repositories;
using SuperJared.Infrastructure.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperJared.Infrastructure.Repositories
{
    public class FacturaRepository : IFacturaRepository
    {
        private readonly AppDbContext _context;
        public FacturaRepository(AppDbContext context) { 
            _context = context;
        }

        public async Task<List<FacturaDto>> ObtenerFacturas()
        {
            return await _context.Ventas.Include(v => v.VentaDetalles).Select(f => new FacturaDto
            {
                IdCliente = f.IdCliente,
                IdVendedor = f.IdVendedor,
                FechaHora = f.FechaHora,
                IdFormaPago = f.IdFormaPago,
                SubTotal = f.SubTotal,
                Descuento = f.Descuento,
                Iva = f.Iva,
                total = f.Total,
                Productos = f.VentaDetalles.Select( vd => new ProductosFactura
                {
                    IdProducto = vd.IdProducto,
                    Cantidad = vd.Cantidad,
                }).ToList(),
            }).ToListAsync();
        }
    }
}
