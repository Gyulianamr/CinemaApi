using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaApi.Models;

public partial class Idioma
{
    public int IdIdioma { get; set; }

    public string Nombre { get; set; } = null!;

    public string CodigoIso { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<Funcione> Funciones { get; set; } = new List<Funcione>();

    [JsonIgnore]
    public virtual ICollection<Pelicula> IdPeliculas { get; set; } = new List<Pelicula>();
}
