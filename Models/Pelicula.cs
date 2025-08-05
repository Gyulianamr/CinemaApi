using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class Pelicula
{
    public int IdPelicula { get; set; }

    public string Titulo { get; set; } = null!;

    public int IdGenero { get; set; }

    public int IdClasificacion { get; set; }

    public int IdDirector { get; set; }

    public int Duracion { get; set; }

    public DateOnly? FechaEstreno { get; set; }

    public string? Sinopsis { get; set; }

    public string? Poster { get; set; }

    public virtual ICollection<Cartelera> Carteleras { get; set; } = new List<Cartelera>();

    public virtual ClasificacionesPelicula IdClasificacionNavigation { get; set; } = null!;

    public virtual Directore IdDirectorNavigation { get; set; } = null!;

    public virtual GenerosPelicula IdGeneroNavigation { get; set; } = null!;

    public virtual ICollection<PeliculasActore> PeliculasActores { get; set; } = new List<PeliculasActore>();

    public virtual ICollection<Idioma> IdIdiomas { get; set; } = new List<Idioma>();
}
