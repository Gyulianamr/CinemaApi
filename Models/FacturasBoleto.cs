using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaApi.Models;

public partial class FacturasBoleto
{
    public int IdFactura { get; set; }

    public int IdBoleto { get; set; }

    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal Subtotal { get; set; }
    [JsonIgnore]
    public virtual Boleto IdBoletoNavigation { get; set; } = null!;
    [JsonIgnore]
    public virtual Factura IdFacturaNavigation { get; set; } = null!;
}
