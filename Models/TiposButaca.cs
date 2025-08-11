using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaApi.Models;

public partial class TiposButaca
{
    public int IdTipoButaca { get; set; }

    public string Nombre { get; set; } = null!;

    public decimal PrecioAdicional { get; set; }
    [JsonIgnore]
    public virtual ICollection<Butaca> Butacas { get; set; } = new List<Butaca>();
}
