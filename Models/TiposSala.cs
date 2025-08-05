using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class TiposSala
{
    public int IdTipoSala { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Sala> Salas { get; set; } = new List<Sala>();
}
