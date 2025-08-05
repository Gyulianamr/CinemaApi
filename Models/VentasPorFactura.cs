using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class VentasPorFactura
{
    public int IdFactura { get; set; }

    public DateTime FechaVenta { get; set; }

    public string Cliente { get; set; } = null!;

    public string Empleado { get; set; } = null!;

    public string MetodoPago { get; set; } = null!;

    public decimal MontoTotal { get; set; }
}
