using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;


namespace CinemaApi.Models;

public partial class ClasificacionesPelicula
{
    public int IdClasificacion { get; set; }

    public string Nombre { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<Pelicula> Peliculas { get; set; } = new List<Pelicula>();
}
