using System;
using System.Collections.Generic;

namespace SuperJared.Infrastructure.Data.Entities;

public partial class SubCategorium
{
    public int IdSubCategoria { get; set; }

    public int IdCategoria { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual Categorium IdCategoriaNavigation { get; set; } = null!;

    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
