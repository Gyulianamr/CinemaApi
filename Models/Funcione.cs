using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaApi.Models;

public partial class Funcione
{
    public int IdFuncion { get; set; }

    public int IdCartelera { get; set; }

    public decimal Precio { get; set; }

    public int IdIdioma { get; set; }

    [JsonIgnore]
    public virtual ICollection<Boleto> Boletos { get; set; } = new List<Boleto>();

    [JsonIgnore]
    public virtual ICollection<HorariosFuncione> HorariosFunciones { get; set; } = new List<HorariosFuncione>();

    [JsonIgnore]
    public virtual Cartelera IdCarteleraNavigation { get; set; } = null!;

    [JsonIgnore]
    public virtual Idioma IdIdiomaNavigation { get; set; } = null!;
}
