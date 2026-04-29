using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperJared.Application.DTOs
{
    public class FacturaDto
    {
        public int IdCliente { get; set; }
        public int IdVendedor { get; set; }
        public DateTime FechaHora = DateTime.Now;
        public int IdFormaPago { get; set; } 
        public decimal SubTotal { get; set; }
        public int Descuento { get; set; }
        public decimal Iva { get; set; }
        public decimal total { get; set; }
        public List<ProductosFactura> Productos { get; set; } = new List<ProductosFactura>();

    }
}
