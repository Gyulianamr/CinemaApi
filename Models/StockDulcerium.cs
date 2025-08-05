using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class StockDulcerium
{
    public string Producto { get; set; } = null!;

    public string Categoria { get; set; } = null!;

    public string Tamano { get; set; } = null!;

    public decimal Precio { get; set; }

    public int Stock { get; set; }
}
