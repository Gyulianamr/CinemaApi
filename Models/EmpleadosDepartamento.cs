using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class EmpleadosDepartamento
{
    public int IdEmpleado { get; set; }

    public int IdDepartamento { get; set; }

    public DateOnly FechaAsignacion { get; set; }

    public virtual Departamento IdDepartamentoNavigation { get; set; } = null!;

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;
}
