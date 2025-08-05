using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class Funcione
{
    public int IdFuncion { get; set; }

    public int IdCartelera { get; set; }

    public decimal Precio { get; set; }

    public int IdIdioma { get; set; }

    public virtual ICollection<Boleto> Boletos { get; set; } = new List<Boleto>();

    public virtual ICollection<HorariosFuncione> HorariosFunciones { get; set; } = new List<HorariosFuncione>();

    public virtual Cartelera IdCarteleraNavigation { get; set; } = null!;

    public virtual Idioma IdIdiomaNavigation { get; set; } = null!;
}
