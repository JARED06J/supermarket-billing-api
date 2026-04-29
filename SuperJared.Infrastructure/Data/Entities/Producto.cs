using System;
using System.Collections.Generic;

namespace SuperJared.Infrastructure.Data.Entities;

public partial class Producto
{
    public int IdProducto { get; set; }

    public string CodigoProducto { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string Marca { get; set; } = null!;

    public string Peso { get; set; } = null!;

    public decimal Precio { get; set; }

    public int IdEstado { get; set; }

    public int IdSubcategoria { get; set; }

    public virtual Estado IdEstadoNavigation { get; set; } = null!;

    public virtual SubCategorium IdSubcategoriaNavigation { get; set; } = null!;

    public virtual ICollection<ImagenProducto> ImagenProductos { get; set; } = new List<ImagenProducto>();

    public virtual Inventario? Inventario { get; set; }

    public virtual ICollection<VentaDetalle> VentaDetalles { get; set; } = new List<VentaDetalle>();
}
