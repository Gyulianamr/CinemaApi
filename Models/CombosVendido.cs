using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class CombosVendido
{
    public int IdFactura { get; set; }

    public string Combo { get; set; } = null!;

    public string Producto { get; set; } = null!;

    public string Tamano { get; set; } = null!;

    public int CantidadEnCombo { get; set; }

    public int CantidadVendida { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal Subtotal { get; set; }
}
