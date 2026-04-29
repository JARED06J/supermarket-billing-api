using System;
using System.Collections.Generic;

namespace SuperJared.Infrastructure.Data.Entities;

public partial class Cliente
{
    public int IdCliente { get; set; }

    public string Nombre { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public int IdTipoCliente { get; set; }

    public DateTime FechaHoraCreacion { get; set; }

    public virtual TipoCliente IdTipoClienteNavigation { get; set; } = null!;

    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
}
