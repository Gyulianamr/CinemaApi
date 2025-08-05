using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class TurnosEmpleado
{
    public int IdTurno { get; set; }

    public int IdEmpleado { get; set; }

    public DateOnly Fecha { get; set; }

    public TimeOnly HoraInicio { get; set; }

    public TimeOnly HoraFin { get; set; }

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;
}
