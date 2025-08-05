using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class Telefono
{
    public int IdTelefono { get; set; }

    public int IdPersona { get; set; }

    public string Numero { get; set; } = null!;

    public virtual Persona IdPersonaNavigation { get; set; } = null!;
}
