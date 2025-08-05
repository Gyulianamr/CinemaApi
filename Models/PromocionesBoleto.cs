using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CinemaApi.Models; // Para los modelos Factura, PromocionesBoleto, etc.
public partial class PromocionesBoleto
{
    public int IdPromocionBoleto { get; set; }

    public int IdBoleto { get; set; }

    public int IdPromocion { get; set; }

    public decimal? DescuentoAplicado { get; set; }

    public virtual Boleto IdBoletoNavigation { get; set; } = null!;

    public virtual Promocione IdPromocionNavigation { get; set; } = null!;
}
