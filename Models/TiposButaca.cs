using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class TiposButaca
{
    public int IdTipoButaca { get; set; }

    public string Nombre { get; set; } = null!;

    public decimal PrecioAdicional { get; set; }

    public virtual ICollection<Butaca> Butacas { get; set; } = new List<Butaca>();
}
