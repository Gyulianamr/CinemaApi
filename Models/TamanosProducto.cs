using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class TamanosProducto
{
    public int IdTamanoProducto { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<DetallesProductosTamano> DetallesProductosTamanos { get; set; } = new List<DetallesProductosTamano>();
}
