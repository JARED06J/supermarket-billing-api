using System;
using System.Collections.Generic;

namespace SuperJared.Infrastructure.Data.Entities;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Usuario1 { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public int IdTipoUsuario { get; set; }

    public DateTime FechaHoraCreacion { get; set; }

    public int IdEstado { get; set; }

    public virtual ICollection<Auditorium> Auditoria { get; set; } = new List<Auditorium>();

    public virtual Estado IdEstadoNavigation { get; set; } = null!;

    public virtual TiposDeUsuario IdTipoUsuarioNavigation { get; set; } = null!;
}
