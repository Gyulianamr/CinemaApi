using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaApi.Models;

public partial class CategoriasProducto
{
    public int IdCategoriaProducto { get; set; }

    public string Nombre { get; set; } = null!;
    [JsonIgnore]
    public virtual ICollection<ProductosDulcerium> ProductosDulceria { get; set; } = new List<ProductosDulcerium>();
}
