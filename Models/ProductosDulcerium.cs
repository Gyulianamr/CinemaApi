using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaApi.Models;

public partial class ProductosDulcerium
{
    public int IdProducto { get; set; }

    public string Nombre { get; set; } = null!;

    public int IdCategoriaProducto { get; set; }

    public string? Imagen { get; set; }
    [JsonIgnore]
    public virtual ICollection<DetallesProductosTamano> DetallesProductosTamanos { get; set; } = new List<DetallesProductosTamano>();
    [JsonIgnore]
    public virtual CategoriasProducto IdCategoriaProductoNavigation { get; set; } = null!;
}
