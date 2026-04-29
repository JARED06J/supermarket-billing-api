using SuperJared.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperJared.Application.Interfaces.Repositories
{
    public interface IFacturaRepository
    {
        Task<List<FacturaDto>> ObtenerFacturas();
    }
}
