using System;
using System.Collections.Generic;

namespace SuperJared.Infrastructure.Data.Entities;

public partial class Inventario
{
    public int IdInventario { get; set; }

    public int IdProducto { get; set; }

    public int Cantidad { get; set; }

    public DateTime FechaActualizacion { get; set; }

    public virtual Producto IdProductoNavigation { get; set; } = null!;
}
