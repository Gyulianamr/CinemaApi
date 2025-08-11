using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CinemaApi.Models;

public partial class HorariosFuncione
{
    public int IdHorarioFuncion { get; set; }

    public int IdFuncion { get; set; }

    public DateOnly Fecha { get; set; }

    public TimeOnly HoraInicio { get; set; }

    public TimeOnly HoraFin { get; set; }

    [JsonIgnore]
    public virtual Funcione IdFuncionNavigation { get; set; } = null!;
}
