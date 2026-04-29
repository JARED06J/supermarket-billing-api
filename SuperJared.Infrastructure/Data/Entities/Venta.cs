using System;
using System.Collections.Generic;

namespace SuperJared.Infrastructure.Data.Entities;

public partial class Venta
{
    public int IdVenta { get; set; }

    public int IdCliente { get; set; }

    public int IdVendedor { get; set; }

    public DateTime FechaHora { get; set; }

    public int IdFormaPago { get; set; }

    public decimal SubTotal { get; set; }

    public int Descuento { get; set; }

    public decimal Iva { get; set; }

    public decimal Total { get; set; }

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual FormasPago IdFormaPagoNavigation { get; set; } = null!;

    public virtual Vendedore IdVendedorNavigation { get; set; } = null!;

    public virtual ICollection<VentaDetalle> VentaDetalles { get; set; } = new List<VentaDetalle>();
}
