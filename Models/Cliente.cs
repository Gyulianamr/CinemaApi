using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class Cliente
{
    public int IdCliente { get; set; }

    public int IdPersona { get; set; }

    public DateOnly FechaRegistro { get; set; }

    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();

    public virtual Persona IdPersonaNavigation { get; set; } = null!;
}
