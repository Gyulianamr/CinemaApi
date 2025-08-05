using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CinemaApi.Models; // Para los modelos Factura, PromocionesBoleto, etc.

public partial class Factura
{
    public int IdFactura { get; set; }

    public int IdCliente { get; set; }

    public int IdEmpleado { get; set; }

    public DateTime FechaVenta { get; set; }

    public decimal MontoTotal { get; set; }

    public int IdMetodoPago { get; set; }

    public virtual ICollection<FacturasBoleto> FacturasBoletos { get; set; } = new List<FacturasBoleto>();

    public virtual ICollection<FacturasCombo> FacturasCombos { get; set; } = new List<FacturasCombo>();

    public virtual ICollection<FacturasProducto> FacturasProductos { get; set; } = new List<FacturasProducto>();

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual Empleado IdEmpleadoNavigation { get; set; } = null!;

    public virtual MetodosPago IdMetodoPagoNavigation { get; set; } = null!;
}
