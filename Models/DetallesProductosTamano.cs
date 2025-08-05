using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class DetallesProductosTamano
{
    public int IdDetalle { get; set; }

    public int IdProducto { get; set; }

    public int IdTamanoProducto { get; set; }

    public decimal Precio { get; set; }

    public int Stock { get; set; }

    public virtual ICollection<FacturasProducto> FacturasProductos { get; set; } = new List<FacturasProducto>();

    public virtual ProductosDulcerium IdProductoNavigation { get; set; } = null!;

    public virtual TamanosProducto IdTamanoProductoNavigation { get; set; } = null!;

    public virtual ICollection<ProductosPorCombo> ProductosPorCombos { get; set; } = new List<ProductosPorCombo>();
}
