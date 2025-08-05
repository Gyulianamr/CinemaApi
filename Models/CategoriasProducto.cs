using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class CategoriasProducto
{
    public int IdCategoriaProducto { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<ProductosDulcerium> ProductosDulceria { get; set; } = new List<ProductosDulcerium>();
}
