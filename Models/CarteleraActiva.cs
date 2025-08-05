using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class CarteleraActiva
{
    public int IdCartelera { get; set; }

    public string Pelicula { get; set; } = null!;

    public string Genero { get; set; } = null!;

    public string Sala { get; set; } = null!;

    public string Formato { get; set; } = null!;

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }
}
