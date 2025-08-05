using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class Empleado
{
    public int IdEmpleado { get; set; }

    public int IdPersona { get; set; }

    public string Puesto { get; set; } = null!;

    public decimal? Salario { get; set; }

    public DateOnly FechaContratacion { get; set; }

    public virtual ICollection<EmpleadosDepartamento> EmpleadosDepartamentos { get; set; } = new List<EmpleadosDepartamento>();

    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();

    public virtual Persona IdPersonaNavigation { get; set; } = null!;

    public virtual ICollection<TurnosEmpleado> TurnosEmpleados { get; set; } = new List<TurnosEmpleado>();
}
