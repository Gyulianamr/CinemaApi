using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaApi.Models;

public partial class TamanosProducto
{
    public int IdTamanoProducto { get; set; }

    public string Nombre { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<DetallesProductosTamano> DetallesProductosTamanos { get; set; } = new List<DetallesProductosTamano>();
}
