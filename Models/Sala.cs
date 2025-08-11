using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaApi.Models;

public partial class Sala
{
    public int IdSala { get; set; }

    public string NumeroSala { get; set; } = null!;

    public int IdTipoSala { get; set; }

    public int IdFormato { get; set; }

    public int Capacidad { get; set; }

    [JsonIgnore]
    public virtual ICollection<Butaca> Butacas { get; set; } = new List<Butaca>();
    [JsonIgnore]
    public virtual ICollection<Cartelera> Carteleras { get; set; } = new List<Cartelera>();
    [JsonIgnore]
    public virtual FormatosPelicula IdFormatoNavigation { get; set; } = null!;
    [JsonIgnore]
    public virtual TiposSala IdTipoSalaNavigation { get; set; } = null!;
}
