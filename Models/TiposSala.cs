using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaApi.Models;

public partial class TiposSala
{
    public int IdTipoSala { get; set; }

    public string Nombre { get; set; } = null!;
    [JsonIgnore]
    public virtual ICollection<Sala> Salas { get; set; } = new List<Sala>();
}
