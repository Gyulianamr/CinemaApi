using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaApi.Models;

public partial class Cartelera
{
    public int IdCartelera { get; set; }

    public int IdPelicula { get; set; }

    public int IdSala { get; set; }

    public int IdFormato { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    [JsonIgnore]
    public virtual ICollection<Funcione> Funciones { get; set; } = new List<Funcione>();

    [JsonIgnore]
    public virtual FormatosPelicula IdFormatoNavigation { get; set; } = null!;
    [JsonIgnore]
    public virtual Pelicula IdPeliculaNavigation { get; set; } = null!;
    [JsonIgnore]
    public virtual Sala IdSalaNavigation { get; set; } = null!;
}
