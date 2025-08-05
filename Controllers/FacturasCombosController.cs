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
    [Route("api/[controller]")]
    [ApiController]
    public class FacturasCombosController : ControllerBase
    {
        private readonly TuDbContext _context;

        public FacturasCombosController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/FacturasCombos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FacturasCombo>>> GetFacturasCombos()
        {
            try
            {
                return await _context.FacturasCombos
                    .Include(fc => fc.IdComboNavigation)
                    .Include(fc => fc.IdFacturaNavigation)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Error al recuperar las facturas de combos", error = ex.Message });
            }
        }

        // GET: api/FacturasCombos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FacturasCombo>> GetFacturasCombo(int id)
        {
            try
            {
                var facturasCombo = await _context.FacturasCombos
                    .Include(fc => fc.IdComboNavigation)
                    .Include(fc => fc.IdFacturaNavigation)
                    .FirstOrDefaultAsync(fc => fc.IdFactura == id);

                if (facturasCombo == null)
                {
                    return NotFound(new { message = $"Factura de combo con ID {id} no encontrada" });
                }

                return facturasCombo;
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al recuperar la factura de combo con ID {id}", error = ex.Message });
            }
        }

        // GET: api/FacturasCombos/ByFactura/5
        [HttpGet("ByFactura/{facturaId}")]
        public async Task<ActionResult<IEnumerable<FacturasCombo>>> GetCombosByFactura(int facturaId)
        {
            try
            {
                var combos = await _context.FacturasCombos
                    .Include(fc => fc.IdComboNavigation)
                    .Where(fc => fc.IdFactura == facturaId)
                    .ToListAsync();

                if (!combos.Any())
                {
                    return NotFound(new { message = $"No se encontraron combos para la factura con ID {facturaId}" });
                }

                return combos;
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al recuperar combos para la factura con ID {facturaId}", error = ex.Message });
            }
        }

        // PUT: api/FacturasCombos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFacturasCombo(int id, FacturasCombo facturasCombo)
        {
            try
            {
                if (id != facturasCombo.IdFactura)
                {
                    return BadRequest(new { message = "El ID en la URL no coincide con el ID en el cuerpo de la solicitud" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Validar que existan las entidades relacionadas
                var comboExists = await _context.Combos.AnyAsync(c => c.IdCombo == facturasCombo.IdCombo);
                var facturaExists = await _context.Facturas.AnyAsync(f => f.IdFactura == facturasCombo.IdFactura);

                if (!comboExists || !facturaExists)
                {
                    return BadRequest(new { message = "El combo o la factura asociados no existen" });
                }

                // Calcular subtotal automáticamente
                facturasCombo.Subtotal = facturasCombo.Cantidad * facturasCombo.PrecioUnitario;

                _context.Entry(facturasCombo).State = EntityState.Modified;

                try
                {
                    await _context.SaveChangesAsync();
                    await ActualizarMontoTotalFactura(facturasCombo.IdFactura);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FacturasComboExists(id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al actualizar la factura de combo con ID {id}", error = ex.Message });
            }
        }

        // POST: api/FacturasCombos
        [HttpPost]
        public async Task<ActionResult<FacturasCombo>> PostFacturasCombo(FacturasCombo facturasCombo)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Validar que existan las entidades relacionadas
                var comboExists = await _context.Combos.AnyAsync(c => c.IdCombo == facturasCombo.IdCombo);
                var facturaExists = await _context.Facturas.AnyAsync(f => f.IdFactura == facturasCombo.IdFactura);

                if (!comboExists || !facturaExists)
                {
                    return BadRequest(new { message = "El combo o la factura asociados no existen" });
                }

                // Calcular subtotal automáticamente
                facturasCombo.Subtotal = facturasCombo.Cantidad * facturasCombo.PrecioUnitario;

                _context.FacturasCombos.Add(facturasCombo);
                await _context.SaveChangesAsync();

                // Actualizar el monto total de la factura
                await ActualizarMontoTotalFactura(facturasCombo.IdFactura);

                return CreatedAtAction("GetFacturasCombo",
                    new { id = facturasCombo.IdFactura },
                    facturasCombo);
            }
            catch (DbUpdateException ex)
            {
                if (FacturasComboExists(facturasCombo.IdFactura))
                {
                    return Conflict(new { message = "Ya existe una factura de combo con este ID" });
                }
                else
                {
                    return StatusCode(StatusCodes.Status500InternalServerError,
                        new { message = "Error al crear la factura de combo", error = ex.Message });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Error al crear la factura de combo", error = ex.Message });
            }
        }

        // DELETE: api/FacturasCombos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFacturasCombo(int id)
        {
            try
            {
                var facturasCombo = await _context.FacturasCombos.FindAsync(id);
                if (facturasCombo == null)
                {
                    return NotFound(new { message = $"Factura de combo con ID {id} no encontrada" });
                }

                int idFactura = facturasCombo.IdFactura;

                _context.FacturasCombos.Remove(facturasCombo);
                await _context.SaveChangesAsync();

                // Actualizar el monto total de la factura
                await ActualizarMontoTotalFactura(idFactura);

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al eliminar la factura de combo con ID {id}", error = ex.Message });
            }
        }

        private bool FacturasComboExists(int id)
        {
            return _context.FacturasCombos.Any(e => e.IdFactura == id);
        }

        private async Task ActualizarMontoTotalFactura(int idFactura)
        {
            var factura = await _context.Facturas
                .Include(f => f.FacturasBoletos)
                .Include(f => f.FacturasCombos)
                .Include(f => f.FacturasProductos)
                .FirstOrDefaultAsync(f => f.IdFactura == idFactura);

            if (factura != null)
            {
                decimal totalBoletos = factura.FacturasBoletos.Sum(fb => fb.Subtotal);
                decimal totalCombos = factura.FacturasCombos.Sum(fc => fc.Subtotal);
                decimal totalProductos = factura.FacturasProductos.Sum(fp => fp.Subtotal);

                factura.MontoTotal = totalBoletos + totalCombos + totalProductos;
                await _context.SaveChangesAsync();
            }
        }
    }
}