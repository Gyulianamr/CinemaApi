using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class HorariosFuncionesActuale
{
    public int IdHorarioFuncion { get; set; }

    public string Pelicula { get; set; } = null!;

    public string Sala { get; set; } = null!;

    public int IdIdioma { get; set; }

    public string Idioma { get; set; } = null!;

    public string Formato { get; set; } = null!;

    public DateOnly Fecha { get; set; }

    public TimeOnly HoraInicio { get; set; }

    public TimeOnly HoraFin { get; set; }

    public decimal Precio { get; set; }
}
