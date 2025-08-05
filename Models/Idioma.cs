using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class Idioma
{
    public int IdIdioma { get; set; }

    public string Nombre { get; set; } = null!;

    public string CodigoIso { get; set; } = null!;

    public virtual ICollection<Funcione> Funciones { get; set; } = new List<Funcione>();

    public virtual ICollection<Pelicula> IdPeliculas { get; set; } = new List<Pelicula>();
}
