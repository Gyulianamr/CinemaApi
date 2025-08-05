using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class Promocione
{
    public int IdPromocion { get; set; }

    public string Nombre { get; set; } = null!;

    public decimal? PorcentajeDescuento { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    public virtual ICollection<PromocionesBoleto> PromocionesBoletos { get; set; } = new List<PromocionesBoleto>();
}
