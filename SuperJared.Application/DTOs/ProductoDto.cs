using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperJared.Application.DTOs
{
    public class ProductoDto
    {
        public int Id { get; set; }
        public string? CodigoProducto { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Marca { get; set; }
        public string Peso { get; set; }
        public decimal Precio { get; set; }
        public int IdSubCategoria { get; set; }
        public int IdEstado { get; set; }
    }
}
