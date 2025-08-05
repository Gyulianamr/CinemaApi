using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class Directore
{
    public int IdDirector { get; set; }

    public int IdPersona { get; set; }

    public virtual Persona IdPersonaNavigation { get; set; } = null!;

    public virtual ICollection<Pelicula> Peliculas { get; set; } = new List<Pelicula>();
}
