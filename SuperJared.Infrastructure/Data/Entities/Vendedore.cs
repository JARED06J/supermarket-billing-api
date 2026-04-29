using System;
using System.Collections.Generic;

namespace SuperJared.Infrastructure.Data.Entities;

public partial class Vendedore
{
    public int IdVendedor { get; set; }

    public string Nombre { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public string CuentaBancaria { get; set; } = null!;

    public DateTime FechaHoraIngreso { get; set; }

    public int IdEstado { get; set; }

    public virtual Estado IdEstadoNavigation { get; set; } = null!;

    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
}
