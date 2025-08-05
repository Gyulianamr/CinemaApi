using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class FormatosPelicula
{
    public int IdFormato { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Cartelera> Carteleras { get; set; } = new List<Cartelera>();

    public virtual ICollection<Sala> Salas { get; set; } = new List<Sala>();
}
