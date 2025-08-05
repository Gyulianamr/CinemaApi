using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class Actore
{
    public int IdActor { get; set; }

    public int IdPersona { get; set; }

    public virtual Persona IdPersonaNavigation { get; set; } = null!;

    public virtual ICollection<PeliculasActore> PeliculasActores { get; set; } = new List<PeliculasActore>();
}
