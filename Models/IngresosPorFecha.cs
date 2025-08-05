using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class IngresosPorFecha
{
    public DateOnly? Fecha { get; set; }

    public int? NumeroFacturas { get; set; }

    public decimal? IngresosTotales { get; set; }
}
