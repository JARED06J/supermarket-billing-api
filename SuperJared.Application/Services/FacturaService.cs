using SuperJared.Application.DTOs;
using SuperJared.Application.Interfaces.Repositories;
using SuperJared.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperJared.Application.Services
{
    public class FacturaService : IFacturaService
    {
        private readonly IFacturaRepository _repository;
        public FacturaService(IFacturaRepository repository) {
            _repository = repository;
        }

        public async Task<List<FacturaDto>> ObtenerFacturas()
        {
            return await _repository.ObtenerFacturas();
        }

        /*public async Task<FacturaDto> Facturar(FacturaDto factura)
        {
            
        }*/
    }
}
