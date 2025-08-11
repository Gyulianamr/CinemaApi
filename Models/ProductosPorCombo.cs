using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaApi.Models;

public partial class ProductosPorCombo
{
    public int IdProductoPorCombo { get; set; }

    public int IdCombo { get; set; }

    public int IdDetalleProductoTamano { get; set; }

    public int Cantidad { get; set; }

    [JsonIgnore]
    public virtual Combo IdComboNavigation { get; set; } = null!;
    [JsonIgnore]
    public virtual DetallesProductosTamano IdDetalleProductoTamanoNavigation { get; set; } = null!;
}
