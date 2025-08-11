using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaApi.Models;

public partial class FacturasProducto
{
    public int IdFactura { get; set; }

    public int IdDetalleProductoTamano { get; set; }

    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal Subtotal { get; set; }
    [JsonIgnore]
    public virtual DetallesProductosTamano IdDetalleProductoTamanoNavigation { get; set; } = null!;
    [JsonIgnore]
    public virtual Factura IdFacturaNavigation { get; set; } = null!;
}
