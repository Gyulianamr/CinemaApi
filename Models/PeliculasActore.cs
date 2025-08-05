using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class PeliculasActore
{
    public int IdPelicula { get; set; }

    public int IdActor { get; set; }

    public string Rol { get; set; } = null!;

    public virtual Actore IdActorNavigation { get; set; } = null!;

    public virtual Pelicula IdPeliculaNavigation { get; set; } = null!;
}
