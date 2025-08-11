using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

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
    [JsonIgnore]
    public virtual ICollection<Actore> Actores { get; set; } = new List<Actore>();
    [JsonIgnore]
    public virtual ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();
    [JsonIgnore]
    public virtual ICollection<Directore> Directores { get; set; } = new List<Directore>();
    [JsonIgnore]
    public virtual ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();
    [JsonIgnore]
    public virtual ICollection<Telefono> Telefonos { get; set; } = new List<Telefono>();
}
