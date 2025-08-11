using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CinemaApi.Models;

namespace CinemaApi.Controllers
{
    // DTOs definidos dentro del controlador
    public class FacturaDto
    {
        public int IdFactura { get; set; }
        public int IdCliente { get; set; }
        public string ClienteNombre { get; set; } = null!;
        public int IdEmpleado { get; set; }
        public string EmpleadoNombre { get; set; } = null!;
        public int IdMetodoPago { get; set; }
        public string MetodoPagoNombre { get; set; } = null!;
        public DateTime FechaVenta { get; set; }
        public decimal MontoTotal { get; set; }
        public List<FacturasBoletoDto> FacturasBoletos { get; set; } = new List<FacturasBoletoDto>();
        public List<FacturasProductoDto> FacturasProductos { get; set; } = new List<FacturasProductoDto>();
        public List<FacturasComboDto> FacturasCombos { get; set; } = new List<FacturasComboDto>();
    }

    public class FacturasBoletoDto
    {
        public int IdBoleto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
        public string EstadoBoleto { get; set; } = null!;
        public int IdButaca { get; set; }
        public int IdFuncion { get; set; }
        public int IdTipoEntrada { get; set; }
    }

    public class FacturasProductoDto
    {
        public int IdDetalleProductoTamano { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
        public string ProductoNombre { get; set; } = null!;
        public string TamanoNombre { get; set; } = null!;
    }

    public class FacturasComboDto
    {
        public int IdCombo { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
        public string ComboNombre { get; set; } = null!;
    }

    [Route("api/[controller]")]
    [ApiController]
    public class FacturasController : ControllerBase
    {
        private readonly TuDbContext _context;

        public FacturasController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/Facturas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FacturaDto>>> GetFacturas()
        {
            var facturas = await _context.Facturas
                .Include(f => f.IdClienteNavigation).ThenInclude(c => c.IdPersonaNavigation)
                .Include(f => f.IdEmpleadoNavigation).ThenInclude(e => e.IdPersonaNavigation)
                .Include(f => f.IdMetodoPagoNavigation)
                .Include(f => f.FacturasBoletos).ThenInclude(fb => fb.IdBoletoNavigation)
                .Include(f => f.FacturasProductos).ThenInclude(fp => fp.IdDetalleProductoTamanoNavigation)
                    .ThenInclude(d => d.IdProductoNavigation)
                .Include(f => f.FacturasProductos).ThenInclude(fp => fp.IdDetalleProductoTamanoNavigation)
                    .ThenInclude(d => d.IdTamanoProductoNavigation)
                .Include(f => f.FacturasCombos).ThenInclude(fc => fc.IdComboNavigation)
                .ToListAsync();

            var facturasDto = facturas.Select(f => new FacturaDto
            {
                IdFactura = f.IdFactura,
                IdCliente = f.IdCliente,
                ClienteNombre = $"{f.IdClienteNavigation.IdPersonaNavigation.Pnombre} {f.IdClienteNavigation.IdPersonaNavigation.Papellido}",
                IdEmpleado = f.IdEmpleado,
                EmpleadoNombre = $"{f.IdEmpleadoNavigation.IdPersonaNavigation.Pnombre} {f.IdEmpleadoNavigation.IdPersonaNavigation.Papellido}",
                IdMetodoPago = f.IdMetodoPago,
                MetodoPagoNombre = f.IdMetodoPagoNavigation.Nombre,
                FechaVenta = f.FechaVenta,
                MontoTotal = f.MontoTotal,
                FacturasBoletos = f.FacturasBoletos.Select(fb => new FacturasBoletoDto
                {
                    IdBoleto = fb.IdBoleto,
                    Cantidad = fb.Cantidad,
                    PrecioUnitario = fb.PrecioUnitario,
                    Subtotal = fb.Subtotal,
                    EstadoBoleto = fb.IdBoletoNavigation.EstadoBoleto,
                    IdButaca = fb.IdBoletoNavigation.IdButaca,
                    IdFuncion = fb.IdBoletoNavigation.IdFuncion,
                    IdTipoEntrada = fb.IdBoletoNavigation.IdTipoEntrada
                }).ToList(),
                FacturasProductos = f.FacturasProductos.Select(fp => new FacturasProductoDto
                {
                    IdDetalleProductoTamano = fp.IdDetalleProductoTamano,
                    Cantidad = fp.Cantidad,
                    PrecioUnitario = fp.PrecioUnitario,
                    Subtotal = fp.Subtotal,
                    ProductoNombre = fp.IdDetalleProductoTamanoNavigation.IdProductoNavigation.Nombre,
                    TamanoNombre = fp.IdDetalleProductoTamanoNavigation.IdTamanoProductoNavigation.Nombre
                }).ToList(),
                FacturasCombos = f.FacturasCombos.Select(fc => new FacturasComboDto
                {
                    IdCombo = fc.IdCombo,
                    Cantidad = fc.Cantidad,
                    PrecioUnitario = fc.PrecioUnitario,
                    Subtotal = fc.Subtotal,
                    ComboNombre = fc.IdComboNavigation.Nombre
                }).ToList()
            }).ToList();

            return facturasDto;
        }

        // GET: api/Facturas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FacturaDto>> GetFactura(int id)
        {
            var factura = await _context.Facturas
                .Include(f => f.IdClienteNavigation).ThenInclude(c => c.IdPersonaNavigation)
                .Include(f => f.IdEmpleadoNavigation).ThenInclude(e => e.IdPersonaNavigation)
                .Include(f => f.IdMetodoPagoNavigation)
                .Include(f => f.FacturasBoletos).ThenInclude(fb => fb.IdBoletoNavigation)
                .Include(f => f.FacturasProductos).ThenInclude(fp => fp.IdDetalleProductoTamanoNavigation)
                    .ThenInclude(d => d.IdProductoNavigation)
                .Include(f => f.FacturasProductos).ThenInclude(fp => fp.IdDetalleProductoTamanoNavigation)
                    .ThenInclude(d => d.IdTamanoProductoNavigation)
                .Include(f => f.FacturasCombos).ThenInclude(fc => fc.IdComboNavigation)
                .FirstOrDefaultAsync(f => f.IdFactura == id);

            if (factura == null)
            {
                return NotFound();
            }

            var facturaDto = new FacturaDto
            {
                IdFactura = factura.IdFactura,
                IdCliente = factura.IdCliente,
                ClienteNombre = $"{factura.IdClienteNavigation.IdPersonaNavigation.Pnombre} {factura.IdClienteNavigation.IdPersonaNavigation.Papellido}",
                IdEmpleado = factura.IdEmpleado,
                EmpleadoNombre = $"{factura.IdEmpleadoNavigation.IdPersonaNavigation.Pnombre} {factura.IdEmpleadoNavigation.IdPersonaNavigation.Papellido}",
                IdMetodoPago = factura.IdMetodoPago,
                MetodoPagoNombre = factura.IdMetodoPagoNavigation.Nombre,
                FechaVenta = factura.FechaVenta,
                MontoTotal = factura.MontoTotal,
                FacturasBoletos = factura.FacturasBoletos.Select(fb => new FacturasBoletoDto
                {
                    IdBoleto = fb.IdBoleto,
                    Cantidad = fb.Cantidad,
                    PrecioUnitario = fb.PrecioUnitario,
                    Subtotal = fb.Subtotal,
                    EstadoBoleto = fb.IdBoletoNavigation.EstadoBoleto,
                    IdButaca = fb.IdBoletoNavigation.IdButaca,
                    IdFuncion = fb.IdBoletoNavigation.IdFuncion,
                    IdTipoEntrada = fb.IdBoletoNavigation.IdTipoEntrada
                }).ToList(),
                FacturasProductos = factura.FacturasProductos.Select(fp => new FacturasProductoDto
                {
                    IdDetalleProductoTamano = fp.IdDetalleProductoTamano,
                    Cantidad = fp.Cantidad,
                    PrecioUnitario = fp.PrecioUnitario,
                    Subtotal = fp.Subtotal,
                    ProductoNombre = fp.IdDetalleProductoTamanoNavigation.IdProductoNavigation.Nombre,
                    TamanoNombre = fp.IdDetalleProductoTamanoNavigation.IdTamanoProductoNavigation.Nombre
                }).ToList(),
                FacturasCombos = factura.FacturasCombos.Select(fc => new FacturasComboDto
                {
                    IdCombo = fc.IdCombo,
                    Cantidad = fc.Cantidad,
                    PrecioUnitario = fc.PrecioUnitario,
                    Subtotal = fc.Subtotal,
                    ComboNombre = fc.IdComboNavigation.Nombre
                }).ToList()
            };

            return facturaDto;
        }

        // POST: api/Facturas
        [HttpPost]
        public async Task<ActionResult<Factura>> PostFactura(Factura factura)
        {
            // Validaciones iniciales
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verificar que el cliente, empleado y método de pago existan
            if (!await _context.Clientes.AnyAsync(c => c.IdCliente == factura.IdCliente))
            {
                return BadRequest("El cliente especificado no existe.");
            }

            if (!await _context.Empleados.AnyAsync(e => e.IdEmpleado == factura.IdEmpleado))
            {
                return BadRequest("El empleado especificado no existe.");
            }

            if (!await _context.MetodosPagos.AnyAsync(m => m.IdMetodoPago == factura.IdMetodoPago))
            {
                return BadRequest("El método de pago especificado no existe.");
            }

            // Validar relaciones con boletos, productos y combos
            decimal montoTotal = 0;

            // Validar FacturasBoletos
            if (factura.FacturasBoletos != null && factura.FacturasBoletos.Any())
            {
                foreach (var fb in factura.FacturasBoletos)
                {
                    var boleto = await _context.Boletos.FindAsync(fb.IdBoleto);
                    if (boleto == null)
                    {
                        return BadRequest($"El boleto con ID {fb.IdBoleto} no existe.");
                    }
                    if (fb.Cantidad <= 0 || fb.PrecioUnitario < 0)
                    {
                        return BadRequest("La cantidad y el precio unitario de los boletos deben ser válidos.");
                    }
                    fb.Subtotal = fb.Cantidad * fb.PrecioUnitario;

                    // Aplicar descuentos de promociones si existen
                    var promociones = await _context.PromocionesBoletos
                        .Where(pb => pb.IdBoleto == fb.IdBoleto)
                        .Include(pb => pb.IdPromocionNavigation)
                        .Where(pb => pb.IdPromocionNavigation.FechaInicio <= DateOnly.FromDateTime(DateTime.Now)
                                  && pb.IdPromocionNavigation.FechaFin >= DateOnly.FromDateTime(DateTime.Now))
                        .ToListAsync();

                    foreach (var promo in promociones)
                    {
                        if (promo.IdPromocionNavigation.PorcentajeDescuento.HasValue)
                        {
                            decimal descuento = fb.Subtotal * (promo.IdPromocionNavigation.PorcentajeDescuento.Value / 100);
                            promo.DescuentoAplicado = descuento;
                            fb.Subtotal -= descuento;
                        }
                    }

                    montoTotal += fb.Subtotal;
                }
            }

            // Validar FacturasProductos
            if (factura.FacturasProductos != null && factura.FacturasProductos.Any())
            {
                foreach (var fp in factura.FacturasProductos)
                {
                    var detalle = await _context.DetallesProductosTamanos.FindAsync(fp.IdDetalleProductoTamano);
                    if (detalle == null)
                    {
                        return BadRequest($"El producto con ID {fp.IdDetalleProductoTamano} no existe.");
                    }
                    if (fp.Cantidad <= 0 || fp.PrecioUnitario < 0)
                    {
                        return BadRequest("La cantidad y el precio unitario de los productos deben ser válidos.");
                    }
                    if (detalle.Stock < fp.Cantidad)
                    {
                        return BadRequest($"No hay suficiente stock para el producto con ID {fp.IdDetalleProductoTamano}.");
                    }
                    fp.Subtotal = fp.Cantidad * fp.PrecioUnitario;
                    montoTotal += fp.Subtotal;

                    // Actualizar stock
                    detalle.Stock -= fp.Cantidad;
                }
            }

            // Validar FacturasCombos
            if (factura.FacturasCombos != null && factura.FacturasCombos.Any())
            {
                foreach (var fc in factura.FacturasCombos)
                {
                    var combo = await _context.Combos.FindAsync(fc.IdCombo);
                    if (combo == null)
                    {
                        return BadRequest($"El combo con ID {fc.IdCombo} no existe.");
                    }
                    if (fc.Cantidad <= 0 || fc.PrecioUnitario < 0)
                    {
                        return BadRequest("La cantidad y el precio unitario de los combos deben ser válidos.");
                    }
                    fc.Subtotal = fc.Cantidad * fc.PrecioUnitario;
                    montoTotal += fc.Subtotal;

                    // Verificar stock de productos en el combo
                    var productosCombo = await _context.ProductosPorCombos
                        .Where(pc => pc.IdCombo == fc.IdCombo)
                        .Include(pc => pc.IdDetalleProductoTamanoNavigation)
                        .ToListAsync();
                    foreach (var pc in productosCombo)
                    {
                        if (pc.IdDetalleProductoTamanoNavigation.Stock < pc.Cantidad * fc.Cantidad)
                        {
                            return BadRequest($"No hay suficiente stock para el producto en el combo con ID {fc.IdCombo}.");
                        }
                        pc.IdDetalleProductoTamanoNavigation.Stock -= pc.Cantidad * fc.Cantidad;
                    }
                }
            }

            // Asignar el monto total calculado
            factura.MontoTotal = montoTotal;
            factura.FechaVenta = DateTime.Now;

            // Agregar la factura al contexto
            _context.Facturas.Add(factura);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                return BadRequest($"Error al guardar la factura: {ex.InnerException?.Message}");
            }

            return CreatedAtAction(nameof(GetFactura), new { id = factura.IdFactura }, factura);
        }

        // PUT: api/Facturas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFactura(int id, Factura factura)
        {
            if (id != factura.IdFactura)
            {
                return BadRequest("El ID de la factura no coincide.");
            }

            // Verificar si la factura existe
            var facturaExistente = await _context.Facturas
                .Include(f => f.FacturasBoletos)
                .Include(f => f.FacturasProductos)
                .Include(f => f.FacturasCombos)
                .FirstOrDefaultAsync(f => f.IdFactura == id);

            if (facturaExistente == null)
            {
                return NotFound();
            }

            // Validar que el cliente, empleado y método de pago existan
            if (!await _context.Clientes.AnyAsync(c => c.IdCliente == factura.IdCliente))
            {
                return BadRequest("El cliente especificado no existe.");
            }

            if (!await _context.Empleados.AnyAsync(e => e.IdEmpleado == factura.IdEmpleado))
            {
                return BadRequest("El empleado especificado no existe.");
            }

            if (!await _context.MetodosPagos.AnyAsync(m => m.IdMetodoPago == factura.IdMetodoPago))
            {
                return BadRequest("El método de pago especificado no existe.");
            }

            // Restaurar stock de productos y combos antes de actualizar
            foreach (var fp in facturaExistente.FacturasProductos)
            {
                var detalle = await _context.DetallesProductosTamanos.FindAsync(fp.IdDetalleProductoTamano);
                if (detalle != null)
                {
                    detalle.Stock += fp.Cantidad;
                }
            }

            foreach (var fc in facturaExistente.FacturasCombos)
            {
                var productosCombo = await _context.ProductosPorCombos
                    .Where(pc => pc.IdCombo == fc.IdCombo)
                    .Include(pc => pc.IdDetalleProductoTamanoNavigation)
                    .ToListAsync();
                foreach (var pc in productosCombo)
                {
                    if (pc.IdDetalleProductoTamanoNavigation != null)
                    {
                        pc.IdDetalleProductoTamanoNavigation.Stock += pc.Cantidad * fc.Cantidad;
                    }
                }
            }

            // Limpiar relaciones existentes
            _context.FacturasBoletos.RemoveRange(facturaExistente.FacturasBoletos);
            _context.FacturasProductos.RemoveRange(facturaExistente.FacturasProductos);
            _context.FacturasCombos.RemoveRange(facturaExistente.FacturasCombos);

            // Recalcular monto total y actualizar relaciones
            decimal montoTotal = 0;

            if (factura.FacturasBoletos != null && factura.FacturasBoletos.Any())
            {
                foreach (var fb in factura.FacturasBoletos)
                {
                    var boleto = await _context.Boletos.FindAsync(fb.IdBoleto);
                    if (boleto == null)
                    {
                        return BadRequest($"El boleto con ID {fb.IdBoleto} no existe.");
                    }
                    if (fb.Cantidad <= 0 || fb.PrecioUnitario < 0)
                    {
                        return BadRequest("La cantidad y el precio unitario de los boletos deben ser válidos.");
                    }
                    fb.Subtotal = fb.Cantidad * fb.PrecioUnitario;

                    var promociones = await _context.PromocionesBoletos
                        .Where(pb => pb.IdBoleto == fb.IdBoleto)
                        .Include(pb => pb.IdPromocionNavigation)
                        .Where(pb => pb.IdPromocionNavigation.FechaInicio <= DateOnly.FromDateTime(DateTime.Now)
                                  && pb.IdPromocionNavigation.FechaFin >= DateOnly.FromDateTime(DateTime.Now))
                        .ToListAsync();

                    foreach (var promo in promociones)
                    {
                        if (promo.IdPromocionNavigation.PorcentajeDescuento.HasValue)
                        {
                            decimal descuento = fb.Subtotal * (promo.IdPromocionNavigation.PorcentajeDescuento.Value / 100);
                            promo.DescuentoAplicado = descuento;
                            fb.Subtotal -= descuento;
                        }
                    }

                    montoTotal += fb.Subtotal;
                    fb.IdFactura = id;
                    _context.FacturasBoletos.Add(fb);
                }
            }

            if (factura.FacturasProductos != null && factura.FacturasProductos.Any())
            {
                foreach (var fp in factura.FacturasProductos)
                {
                    var detalle = await _context.DetallesProductosTamanos.FindAsync(fp.IdDetalleProductoTamano);
                    if (detalle == null || detalle.Stock < fp.Cantidad)
                    {
                        return BadRequest($"No hay suficiente stock para el producto con ID {fp.IdDetalleProductoTamano}.");
                    }
                    if (fp.Cantidad <= 0 || fp.PrecioUnitario < 0)
                    {
                        return BadRequest("La cantidad y el precio unitario de los productos deben ser válidos.");
                    }
                    fp.Subtotal = fp.Cantidad * fp.PrecioUnitario;
                    montoTotal += fp.Subtotal;
                    detalle.Stock -= fp.Cantidad;
                    fp.IdFactura = id;
                    _context.FacturasProductos.Add(fp);
                }
            }

            if (factura.FacturasCombos != null && factura.FacturasCombos.Any())
            {
                foreach (var fc in factura.FacturasCombos)
                {
                    var combo = await _context.Combos.FindAsync(fc.IdCombo);
                    if (combo == null)
                    {
                        return BadRequest($"El combo con ID {fc.IdCombo} no existe.");
                    }
                    if (fc.Cantidad <= 0 || fc.PrecioUnitario < 0)
                    {
                        return BadRequest("La cantidad y el precio unitario de los combos deben ser válidos.");
                    }
                    fc.Subtotal = fc.Cantidad * fc.PrecioUnitario;
                    montoTotal += fc.Subtotal;

                    var productosCombo = await _context.ProductosPorCombos
                        .Where(pc => pc.IdCombo == fc.IdCombo)
                        .Include(pc => pc.IdDetalleProductoTamanoNavigation)
                        .ToListAsync();
                    foreach (var pc in productosCombo)
                    {
                        if (pc.IdDetalleProductoTamanoNavigation.Stock < pc.Cantidad * fc.Cantidad)
                        {
                            return BadRequest($"No hay suficiente stock para el producto en el combo con ID {fc.IdCombo}.");
                        }
                        pc.IdDetalleProductoTamanoNavigation.Stock -= pc.Cantidad * fc.Cantidad;
                    }
                    fc.IdFactura = id;
                    _context.FacturasCombos.Add(fc);
                }
            }

            // Actualizar campos de la factura existente
            facturaExistente.IdCliente = factura.IdCliente;
            facturaExistente.IdEmpleado = factura.IdEmpleado;
            facturaExistente.IdMetodoPago = factura.IdMetodoPago;
            facturaExistente.FechaVenta = factura.FechaVenta;
            facturaExistente.MontoTotal = montoTotal;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FacturaExists(id))
                {
                    return NotFound();
                }
                throw;
            }
            catch (DbUpdateException ex)
            {
                return BadRequest($"Error al actualizar la factura: {ex.InnerException?.Message}");
            }

            return NoContent();
        }

        // DELETE: api/Facturas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFactura(int id)
        {
            var factura = await _context.Facturas
                .Include(f => f.FacturasProductos)
                .Include(f => f.FacturasCombos)
                .FirstOrDefaultAsync(f => f.IdFactura == id);

            if (factura == null)
            {
                return NotFound();
            }

            // Restaurar stock de productos y combos
            foreach (var fp in factura.FacturasProductos)
            {
                var detalle = await _context.DetallesProductosTamanos.FindAsync(fp.IdDetalleProductoTamano);
                if (detalle != null)
                {
                    detalle.Stock += fp.Cantidad;
                }
            }

            foreach (var fc in factura.FacturasCombos)
            {
                var productosCombo = await _context.ProductosPorCombos
                    .Where(pc => pc.IdCombo == fc.IdCombo)
                    .Include(pc => pc.IdDetalleProductoTamanoNavigation)
                    .ToListAsync();
                foreach (var pc in productosCombo)
                {
                    if (pc.IdDetalleProductoTamanoNavigation != null)
                    {
                        pc.IdDetalleProductoTamanoNavigation.Stock += pc.Cantidad * fc.Cantidad;
                    }
                }
            }

            _context.Facturas.Remove(factura);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool FacturaExists(int id)
        {
            return _context.Facturas.Any(e => e.IdFactura == id);
        }
    }
}