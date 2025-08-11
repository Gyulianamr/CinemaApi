using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaApi.Models;

public partial class Empleado
{
    public int IdEmpleado { get; set; }

    public int IdPersona { get; set; }

    public string Puesto { get; set; } = null!;

    public decimal? Salario { get; set; }

    public DateOnly FechaContratacion { get; set; }

    [JsonIgnore]
    public virtual ICollection<EmpleadosDepartamento> EmpleadosDepartamentos { get; set; } = new List<EmpleadosDepartamento>();

    [JsonIgnore]
    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();

    public virtual Persona IdPersonaNavigation { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<TurnosEmpleado> TurnosEmpleados { get; set; } = new List<TurnosEmpleado>();
}
