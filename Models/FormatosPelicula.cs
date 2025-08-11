using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaApi.Models;

public partial class FormatosPelicula
{
    public int IdFormato { get; set; }

    public string Nombre { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<Cartelera> Carteleras { get; set; } = new List<Cartelera>();

    [JsonIgnore]
    public virtual ICollection<Sala> Salas { get; set; } = new List<Sala>();
}
