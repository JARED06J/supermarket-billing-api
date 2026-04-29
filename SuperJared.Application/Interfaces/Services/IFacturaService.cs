using SuperJared.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperJared.Application.Interfaces.Services
{
    public interface IFacturaService
    {
        Task<List<FacturaDto>> ObtenerFacturas();
        //Task<FacturaDto> Facturar(FacturaDto factura);
    }
}
