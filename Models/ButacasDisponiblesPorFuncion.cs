using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class ButacasDisponiblesPorFuncion
{
    public int IdHorarioFuncion { get; set; }

    public string Pelicula { get; set; } = null!;

    public string Sala { get; set; } = null!;

    public string Fila { get; set; } = null!;

    public int NumeroButaca { get; set; }

    public string TipoButaca { get; set; } = null!;

    public decimal PrecioAdicional { get; set; }
}
