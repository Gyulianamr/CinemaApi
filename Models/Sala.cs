using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class Sala
{
    public int IdSala { get; set; }

    public string NumeroSala { get; set; } = null!;

    public int IdTipoSala { get; set; }

    public int IdFormato { get; set; }

    public int Capacidad { get; set; }

    public virtual ICollection<Butaca> Butacas { get; set; } = new List<Butaca>();

    public virtual ICollection<Cartelera> Carteleras { get; set; } = new List<Cartelera>();

    public virtual FormatosPelicula IdFormatoNavigation { get; set; } = null!;

    public virtual TiposSala IdTipoSalaNavigation { get; set; } = null!;
}
