using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class TiposEntrada
{
    public int IdTipoEntrada { get; set; }

    public string Nombre { get; set; } = null!;

    public decimal PrecioBase { get; set; }

    public virtual ICollection<Boleto> Boletos { get; set; } = new List<Boleto>();
}
