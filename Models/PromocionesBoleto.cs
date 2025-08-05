using System;
using System.Collections.Generic;

namespace CinemaApi.Models;

public partial class PromocionesBoleto
{
    public int IdPromocionBoleto { get; set; }

    public int IdBoleto { get; set; }

    public int IdPromocion { get; set; }

    public decimal? DescuentoAplicado { get; set; }

    public virtual Boleto IdBoletoNavigation { get; set; } = null!;

    public virtual Promocione IdPromocionNavigation { get; set; } = null!;
}
