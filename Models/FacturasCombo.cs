using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaApi.Models;

public partial class FacturasCombo
{
    public int IdFactura { get; set; }

    public int IdCombo { get; set; }

    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal Subtotal { get; set; }
    [JsonIgnore]
    public virtual Combo IdComboNavigation { get; set; } = null!;
    [JsonIgnore]
    public virtual Factura IdFacturaNavigation { get; set; } = null!;
}
