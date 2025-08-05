using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class Butaca
{
    public int IdButaca { get; set; }

    public int IdSala { get; set; }

    public string Fila { get; set; } = null!;

    public int NumeroButaca { get; set; }

    public int IdTipoButaca { get; set; }

    public bool Disponible { get; set; }

    public virtual ICollection<Boleto> Boletos { get; set; } = new List<Boleto>();

    public virtual Sala IdSalaNavigation { get; set; } = null!;

    public virtual TiposButaca IdTipoButacaNavigation { get; set; } = null!;
}
