using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class Boleto
{
    public int IdBoleto { get; set; }

    public int IdButaca { get; set; }

    public int IdFuncion { get; set; }

    public int IdTipoEntrada { get; set; }

    public decimal Precio { get; set; }

    public string EstadoBoleto { get; set; } = null!;

    public virtual ICollection<FacturasBoleto> FacturasBoletos { get; set; } = new List<FacturasBoleto>();

    public virtual Butaca IdButacaNavigation { get; set; } = null!;

    public virtual Funcione IdFuncionNavigation { get; set; } = null!;

    public virtual TiposEntrada IdTipoEntradaNavigation { get; set; } = null!;

    public virtual ICollection<PromocionesBoleto> PromocionesBoletos { get; set; } = new List<PromocionesBoleto>();
}
