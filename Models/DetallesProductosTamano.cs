using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaApi.Models;

public partial class DetallesProductosTamano
{
    public int IdDetalle { get; set; }

    public int IdProducto { get; set; }

    public int IdTamanoProducto { get; set; }

    public decimal Precio { get; set; }

    public int Stock { get; set; }
    [JsonIgnore]    

    public virtual ICollection<FacturasProducto> FacturasProductos { get; set; } = new List<FacturasProducto>();
    [JsonIgnore]

    public virtual ProductosDulcerium IdProductoNavigation { get; set; } = null!;
    [JsonIgnore]

    public virtual TamanosProducto IdTamanoProductoNavigation { get; set; } = null!;
    [JsonIgnore]

    public virtual ICollection<ProductosPorCombo> ProductosPorCombos { get; set; } = new List<ProductosPorCombo>();
}
