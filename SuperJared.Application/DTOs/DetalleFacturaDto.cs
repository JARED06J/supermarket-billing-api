using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperJared.Application.DTOs
{
    public class DetalleFacturaDto
    {
        public int IdVenta { get; set; }
        public int IdProducto {get; set;}
        public int Cantidad { get; set;}
        public decimal Precio { get; set; }
        public decimal? Subtotal { get; set; }

    }
}
