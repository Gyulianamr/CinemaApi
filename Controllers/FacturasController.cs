using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CinemaApi.Models;
using System.ComponentModel.DataAnnotations;

namespace CinemaApi.Controllers
{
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
        public async Task<ActionResult<IEnumerable<FacturaOutputDTO>>> GetFacturas()
        {
            var facturas = await _context.Facturas
                .Include(f => f.IdClienteNavigation).ThenInclude(c => c.IdPersonaNavigation)
                .Include(f => f.IdEmpleadoNavigation).ThenInclude(e => e.IdPersonaNavigation)
                .Include(f => f.IdMetodoPagoNavigation)
                .Include(f => f.FacturasBoletos).ThenInclude(fb => fb.IdBoletoNavigation)
                .Include(f => f.FacturasCombos).ThenInclude(fc => fc.IdComboNavigation)
                .Include(f => f.FacturasProductos).ThenInclude(fp => fp.IdDetalleProductoTamanoNavigation)
                .ToListAsync();

            return facturas.Select(f => MapToFacturaOutputDTO(f)).ToList();
        }

        // GET: api/Facturas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FacturaOutputDTO>> GetFactura(int id)
        {
            var factura = await _context.Facturas
                .Include(f => f.IdClienteNavigation).ThenInclude(c => c.IdPersonaNavigation)
                .Include(f => f.IdEmpleadoNavigation).ThenInclude(e => e.IdPersonaNavigation)
                .Include(f => f.IdMetodoPagoNavigation)
                .Include(f => f.FacturasBoletos).ThenInclude(fb => fb.IdBoletoNavigation)
                .Include(f => f.FacturasCombos).ThenInclude(fc => fc.IdComboNavigation)
                .Include(f => f.FacturasProductos).ThenInclude(fp => fp.IdDetalleProductoTamanoNavigation)
                .FirstOrDefaultAsync(f => f.IdFactura == id);

            if (factura == null)
            {
                return NotFound();
            }

            return MapToFacturaOutputDTO(factura);
        }

        // POST: api/Facturas
        // POST: api/Facturas
        [HttpPost]
        public async Task<ActionResult<FacturaOutputDTO>> PostFactura(FacturaInputDTO facturaInput)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validar que haya al menos un ítem
            if (!facturaInput.FacturasBoletos.Any() && !facturaInput.FacturasCombos.Any() && !facturaInput.FacturasProductos.Any())
            {
                return BadRequest("At least one item (boleto, combo, or producto) must be purchased.");
            }

            // Validar claves foráneas
            if (!await _context.Clientes.AnyAsync(c => c.IdCliente == facturaInput.IdCliente))
                return BadRequest("Invalid Cliente ID");
            if (!await _context.Empleados.AnyAsync(e => e.IdEmpleado == facturaInput.IdEmpleado))
                return BadRequest("Invalid Empleado ID");
            if (!await _context.MetodosPagos.AnyAsync(mp => mp.IdMetodoPago == facturaInput.IdMetodoPago))
                return BadRequest("Invalid MetodoPago ID");

            var factura = new Factura
            {
                IdCliente = facturaInput.IdCliente,
                IdEmpleado = facturaInput.IdEmpleado,
                IdMetodoPago = facturaInput.IdMetodoPago,
                FechaVenta = DateTime.UtcNow,
                MontoTotal = 0,
                FacturasBoletos = new List<FacturasBoleto>(),
                FacturasCombos = new List<FacturasCombo>(),
                FacturasProductos = new List<FacturasProducto>()
            };

            decimal montoTotal = 0;

            // Procesar FacturasBoletos
            foreach (var fbInput in facturaInput.FacturasBoletos)
            {
                var boleto = await _context.Boletos.FindAsync(fbInput.IdBoleto);
                if (boleto == null)
                    return BadRequest($"Invalid Boleto ID: {fbInput.IdBoleto}");

                var subtotal = fbInput.Cantidad * boleto.Precio;
                montoTotal += subtotal;

                factura.FacturasBoletos.Add(new FacturasBoleto
                {
                    IdBoleto = fbInput.IdBoleto,
                    Cantidad = fbInput.Cantidad,
                    PrecioUnitario = boleto.Precio,
                    Subtotal = subtotal
                });
            }

            // Procesar FacturasCombos
            foreach (var fcInput in facturaInput.FacturasCombos)
            {
                var combo = await _context.Combos.FindAsync(fcInput.IdCombo);
                if (combo == null)
                    return BadRequest($"Invalid Combo ID: {fcInput.IdCombo}");

                var subtotal = fcInput.Cantidad * combo.Precio;
                montoTotal += subtotal;

                factura.FacturasCombos.Add(new FacturasCombo
                {
                    IdCombo = fcInput.IdCombo,
                    Cantidad = fcInput.Cantidad,
                    PrecioUnitario = combo.Precio,
                    Subtotal = subtotal
                });
            }

            // Procesar FacturasProductos
            foreach (var fpInput in facturaInput.FacturasProductos)
            {
                var detalle = await _context.DetallesProductosTamanos.FindAsync(fpInput.IdDetalleProductoTamano);
                if (detalle == null)
                    return BadRequest($"Invalid DetalleProductoTamano ID: {fpInput.IdDetalleProductoTamano}");

                var subtotal = fpInput.Cantidad * detalle.Precio;
                montoTotal += subtotal;

                factura.FacturasProductos.Add(new FacturasProducto
                {
                    IdDetalleProductoTamano = fpInput.IdDetalleProductoTamano,
                    Cantidad = fpInput.Cantidad,
                    PrecioUnitario = detalle.Precio,
                    Subtotal = subtotal
                });
            }

            factura.MontoTotal = montoTotal;

            _context.Facturas.Add(factura);
            await _context.SaveChangesAsync();

            // Asignar IdFactura a las entidades relacionadas usando foreach
            foreach (var fb in factura.FacturasBoletos)
            {
                fb.IdFactura = factura.IdFactura;
            }
            foreach (var fc in factura.FacturasCombos)
            {
                fc.IdFactura = factura.IdFactura;
            }
            foreach (var fp in factura.FacturasProductos)
            {
                fp.IdFactura = factura.IdFactura;
            }
            await _context.SaveChangesAsync();

            var facturaOutput = await CreateFacturaOutputDTO(factura);
            return CreatedAtAction(nameof(GetFactura), new { id = factura.IdFactura }, facturaOutput);
        }

        // PUT: api/Facturas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFactura(int id, FacturaInputDTO facturaInput)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!facturaInput.FacturasBoletos.Any() && !facturaInput.FacturasCombos.Any() && !facturaInput.FacturasProductos.Any())
                return BadRequest("At least one item (boleto, combo, or producto) must be purchased.");

            var factura = await _context.Facturas
                .Include(f => f.FacturasBoletos)
                .Include(f => f.FacturasCombos)
                .Include(f => f.FacturasProductos)
                .FirstOrDefaultAsync(f => f.IdFactura == id);

            if (factura == null)
                return NotFound();

            // Validar claves foráneas
            if (!await _context.Clientes.AnyAsync(c => c.IdCliente == facturaInput.IdCliente))
                return BadRequest("Invalid Cliente ID");
            if (!await _context.Empleados.AnyAsync(e => e.IdEmpleado == facturaInput.IdEmpleado))
                return BadRequest("Invalid Empleado ID");
            if (!await _context.MetodosPagos.AnyAsync(mp => mp.IdMetodoPago == facturaInput.IdMetodoPago))
                return BadRequest("Invalid MetodoPago ID");

            // Actualizar propiedades
            factura.IdCliente = facturaInput.IdCliente;
            factura.IdEmpleado = facturaInput.IdEmpleado;
            factura.IdMetodoPago = facturaInput.IdMetodoPago;
            factura.FechaVenta = DateTime.UtcNow;
            factura.MontoTotal = 0;

            // Limpiar entidades relacionadas
            _context.FacturasBoletos.RemoveRange(factura.FacturasBoletos);
            _context.FacturasCombos.RemoveRange(factura.FacturasCombos);
            _context.FacturasProductos.RemoveRange(factura.FacturasProductos);
            factura.FacturasBoletos.Clear();
            factura.FacturasCombos.Clear();
            factura.FacturasProductos.Clear();

            decimal montoTotal = 0;

            // Procesar FacturasBoletos
            foreach (var fbInput in facturaInput.FacturasBoletos)
            {
                var boleto = await _context.Boletos.FindAsync(fbInput.IdBoleto);
                if (boleto == null)
                    return BadRequest($"Invalid Boleto ID: {fbInput.IdBoleto}");

                var subtotal = fbInput.Cantidad * boleto.Precio;
                montoTotal += subtotal;

                factura.FacturasBoletos.Add(new FacturasBoleto
                {
                    IdFactura = factura.IdFactura,
                    IdBoleto = fbInput.IdBoleto,
                    Cantidad = fbInput.Cantidad,
                    PrecioUnitario = boleto.Precio,
                    Subtotal = subtotal
                });
            }

            // Procesar FacturasCombos
            foreach (var fcInput in facturaInput.FacturasCombos)
            {
                var combo = await _context.Combos.FindAsync(fcInput.IdCombo);
                if (combo == null)
                    return BadRequest($"Invalid Combo ID: {fcInput.IdCombo}");

                var subtotal = fcInput.Cantidad * combo.Precio;
                montoTotal += subtotal;

                factura.FacturasCombos.Add(new FacturasCombo
                {
                    IdFactura = factura.IdFactura,
                    IdCombo = fcInput.IdCombo,
                    Cantidad = fcInput.Cantidad,
                    PrecioUnitario = combo.Precio,
                    Subtotal = subtotal
                });
            }

            // Procesar FacturasProductos
            foreach (var fpInput in facturaInput.FacturasProductos)
            {
                var detalle = await _context.DetallesProductosTamanos.FindAsync(fpInput.IdDetalleProductoTamano);
                if (detalle == null)
                    return BadRequest($"Invalid DetalleProductoTamano ID: {fpInput.IdDetalleProductoTamano}");

                var subtotal = fpInput.Cantidad * detalle.Precio;
                montoTotal += subtotal;

                factura.FacturasProductos.Add(new FacturasProducto
                {
                    IdFactura = factura.IdFactura,
                    IdDetalleProductoTamano = fpInput.IdDetalleProductoTamano,
                    Cantidad = fpInput.Cantidad,
                    PrecioUnitario = detalle.Precio,
                    Subtotal = subtotal
                });
            }

            factura.MontoTotal = montoTotal;

            _context.Entry(factura).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Facturas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFactura(int id)
        {
            var factura = await _context.Facturas.FindAsync(id);
            if (factura == null)
                return NotFound();

            _context.Facturas.Remove(factura);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Método auxiliar para mapear Factura a FacturaOutputDTO
        private FacturaOutputDTO MapToFacturaOutputDTO(Factura factura)
        {
            return new FacturaOutputDTO
            {
                IdFactura = factura.IdFactura,
                IdCliente = factura.IdCliente,
                NombreCliente = factura.IdClienteNavigation?.IdPersonaNavigation?.Pnombre ?? "Unknown Client",
                IdEmpleado = factura.IdEmpleado,
                NombreEmpleado = factura.IdEmpleadoNavigation?.IdPersonaNavigation?.Pnombre ?? "Unknown Employee",
                FechaVenta = factura.FechaVenta,
                MontoTotal = factura.MontoTotal,
                IdMetodoPago = factura.IdMetodoPago,
                NombreMetodoPago = factura.IdMetodoPagoNavigation?.Nombre ?? "Unknown Payment Method",
                FacturasBoletos = factura.FacturasBoletos?.Select(fb => new FacturasBoletoOutputDTO
                {
                    IdBoleto = fb.IdBoleto,
                    Cantidad = fb.Cantidad,
                    PrecioUnitario = fb.PrecioUnitario,
                    Subtotal = fb.Subtotal
                }).ToList() ?? new List<FacturasBoletoOutputDTO>(),
                FacturasCombos = factura.FacturasCombos?.Select(fc => new FacturasComboOutputDTO
                {
                    IdCombo = fc.IdCombo,
                    Cantidad = fc.Cantidad,
                    PrecioUnitario = fc.PrecioUnitario,
                    Subtotal = fc.Subtotal
                }).ToList() ?? new List<FacturasComboOutputDTO>(),
                FacturasProductos = factura.FacturasProductos?.Select(fp => new FacturasProductoOutputDTO
                {
                    IdDetalleProductoTamano = fp.IdDetalleProductoTamano,
                    Cantidad = fp.Cantidad,
                    PrecioUnitario = fp.PrecioUnitario,
                    Subtotal = fp.Subtotal
                }).ToList() ?? new List<FacturasProductoOutputDTO>()
            };
        }

        // Método auxiliar para crear FacturaOutputDTO después de guardar
        private async Task<FacturaOutputDTO> CreateFacturaOutputDTO(Factura factura)
        {
            var cliente = await _context.Clientes.Include(c => c.IdPersonaNavigation)
                .FirstOrDefaultAsync(c => c.IdCliente == factura.IdCliente);
            var empleado = await _context.Empleados.Include(e => e.IdPersonaNavigation)
                .FirstOrDefaultAsync(e => e.IdEmpleado == factura.IdEmpleado);
            var metodoPago = await _context.MetodosPagos.FindAsync(factura.IdMetodoPago);

            return new FacturaOutputDTO
            {
                IdFactura = factura.IdFactura,
                IdCliente = factura.IdCliente,
                NombreCliente = cliente?.IdPersonaNavigation?.Pnombre ?? string.Empty,
                IdEmpleado = factura.IdEmpleado,
                NombreEmpleado = empleado?.IdPersonaNavigation?.Pnombre ?? string.Empty,
                FechaVenta = factura.FechaVenta,
                MontoTotal = factura.MontoTotal,
                IdMetodoPago = factura.IdMetodoPago,
                NombreMetodoPago = metodoPago?.Nombre ?? string.Empty,
                FacturasBoletos = factura.FacturasBoletos.Select(fb => new FacturasBoletoOutputDTO
                {
                    IdBoleto = fb.IdBoleto,
                    Cantidad = fb.Cantidad,
                    PrecioUnitario = fb.PrecioUnitario,
                    Subtotal = fb.Subtotal
                }).ToList(),
                FacturasCombos = factura.FacturasCombos.Select(fc => new FacturasComboOutputDTO
                {
                    IdCombo = fc.IdCombo,
                    Cantidad = fc.Cantidad,
                    PrecioUnitario = fc.PrecioUnitario,
                    Subtotal = fc.Subtotal
                }).ToList(),
                FacturasProductos = factura.FacturasProductos.Select(fp => new FacturasProductoOutputDTO
                {
                    IdDetalleProductoTamano = fp.IdDetalleProductoTamano,
                    Cantidad = fp.Cantidad,
                    PrecioUnitario = fp.PrecioUnitario,
                    Subtotal = fp.Subtotal
                }).ToList()
            };
        }
    }

    // DTOs
    public class FacturaInputDTO
    {
        [Required]
        public int IdCliente { get; set; }

        [Required]
        public int IdEmpleado { get; set; }

        [Required]
        public int IdMetodoPago { get; set; }

        public List<FacturasBoletoInputDTO> FacturasBoletos { get; set; } = new List<FacturasBoletoInputDTO>();
        public List<FacturasComboInputDTO> FacturasCombos { get; set; } = new List<FacturasComboInputDTO>();
        public List<FacturasProductoInputDTO> FacturasProductos { get; set; } = new List<FacturasProductoInputDTO>();
    }

    public class FacturasBoletoInputDTO
    {
        [Required]
        public int IdBoleto { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Cantidad must be greater than 0")]
        public int Cantidad { get; set; }
    }

    public class FacturasComboInputDTO
    {
        [Required]
        public int IdCombo { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Cantidad must be greater than 0")]
        public int Cantidad { get; set; }
    }

    public class FacturasProductoInputDTO
    {
        [Required]
        public int IdDetalleProductoTamano { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Cantidad must be greater than 0")]
        public int Cantidad { get; set; }
    }

    public class FacturaOutputDTO
    {
        public int IdFactura { get; set; }
        public int IdCliente { get; set; }
        public string NombreCliente { get; set; } = string.Empty;
        public int IdEmpleado { get; set; }
        public string NombreEmpleado { get; set; } = string.Empty;
        public DateTime FechaVenta { get; set; }
        public decimal MontoTotal { get; set; }
        public int IdMetodoPago { get; set; }
        public string NombreMetodoPago { get; set; } = string.Empty;
        public List<FacturasBoletoOutputDTO> FacturasBoletos { get; set; } = new List<FacturasBoletoOutputDTO>();
        public List<FacturasComboOutputDTO> FacturasCombos { get; set; } = new List<FacturasComboOutputDTO>();
        public List<FacturasProductoOutputDTO> FacturasProductos { get; set; } = new List<FacturasProductoOutputDTO>();
    }

    public class FacturasBoletoOutputDTO
    {
        public int IdBoleto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class FacturasComboOutputDTO
    {
        public int IdCombo { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class FacturasProductoOutputDTO
    {
        public int IdDetalleProductoTamano { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }
}