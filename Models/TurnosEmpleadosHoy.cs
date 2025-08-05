using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class TurnosEmpleadosHoy
{
    public int IdTurno { get; set; }

    public string Empleado { get; set; } = null!;

    public string Puesto { get; set; } = null!;

    public DateOnly Fecha { get; set; }

    public TimeOnly HoraInicio { get; set; }

    public TimeOnly HoraFin { get; set; }
}
