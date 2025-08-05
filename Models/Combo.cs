using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class Combo
{
    public int IdCombo { get; set; }

    public string Nombre { get; set; } = null!;

    public decimal Precio { get; set; }

    public virtual ICollection<FacturasCombo> FacturasCombos { get; set; } = new List<FacturasCombo>();

    public virtual ICollection<ProductosPorCombo> ProductosPorCombos { get; set; } = new List<ProductosPorCombo>();
}
