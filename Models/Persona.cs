using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class Persona
{
    public int IdPersona { get; set; }

    public string Pnombre { get; set; } = null!;

    public string Snombre { get; set; } = null!;

    public string Papellido { get; set; } = null!;

    public string Sapellido { get; set; } = null!;

    public string? Email { get; set; }

    public DateOnly? FechaNacimiento { get; set; }

    public virtual ICollection<Actore> Actores { get; set; } = new List<Actore>();

    public virtual ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();

    public virtual ICollection<Directore> Directores { get; set; } = new List<Directore>();

    public virtual ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();

    public virtual ICollection<Telefono> Telefonos { get; set; } = new List<Telefono>();
}
