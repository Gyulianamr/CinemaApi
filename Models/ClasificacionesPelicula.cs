using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class ClasificacionesPelicula
{
    public int IdClasificacion { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Pelicula> Peliculas { get; set; } = new List<Pelicula>();
}
