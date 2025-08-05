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
    public class FacturasBoletosController : ControllerBase
    {
        private readonly TuDbContext _context;

        public FacturasBoletosController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/FacturasBoletoes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FacturasBoleto>>> GetFacturasBoletos()
        {
            try
            {
                return await _context.FacturasBoletos
                    .Include(fb => fb.IdBoletoNavigation)
                    .Include(fb => fb.IdFacturaNavigation)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Error al recuperar las facturas de boletos", error = ex.Message });
            }
        }

        // GET: api/FacturasBoletoes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FacturasBoleto>> GetFacturasBoleto(int id)
        {
            try
            {
                var facturasBoleto = await _context.FacturasBoletos
                    .Include(fb => fb.IdBoletoNavigation)
                    .Include(fb => fb.IdFacturaNavigation)
                    .FirstOrDefaultAsync(fb => fb.IdFactura == id);

                if (facturasBoleto == null)
                {
                    return NotFound(new { message = $"Factura de boleto con ID {id} no encontrada" });
                }

                return facturasBoleto;
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al recuperar la factura de boleto con ID {id}", error = ex.Message });
            }
        }

        // PUT: api/FacturasBoletoes/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFacturasBoleto(int id, FacturasBoleto facturasBoleto)
        {
            try
            {
                if (id != facturasBoleto.IdFactura)
                {
                    return BadRequest(new { message = "El ID en la URL no coincide con el ID en el cuerpo de la solicitud" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Validar que existan las entidades relacionadas
                var boletoExists = await _context.Boletos.AnyAsync(b => b.IdBoleto == facturasBoleto.IdBoleto);
                var facturaExists = await _context.Facturas.AnyAsync(f => f.IdFactura == facturasBoleto.IdFactura);

                if (!boletoExists || !facturaExists)
                {
                    return BadRequest(new { message = "El boleto o la factura asociados no existen" });
                }

                // Calcular subtotal automáticamente
                facturasBoleto.Subtotal = facturasBoleto.Cantidad * facturasBoleto.PrecioUnitario;

                _context.Entry(facturasBoleto).State = EntityState.Modified;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FacturasBoletoExists(id))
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
                    new { message = $"Error al actualizar la factura de boleto con ID {id}", error = ex.Message });
            }
        }

        // POST: api/FacturasBoletoes
        [HttpPost]
        public async Task<ActionResult<FacturasBoleto>> PostFacturasBoleto(FacturasBoleto facturasBoleto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Validar que existan las entidades relacionadas
                var boletoExists = await _context.Boletos.AnyAsync(b => b.IdBoleto == facturasBoleto.IdBoleto);
                var facturaExists = await _context.Facturas.AnyAsync(f => f.IdFactura == facturasBoleto.IdFactura);

                if (!boletoExists || !facturaExists)
                {
                    return BadRequest(new { message = "El boleto o la factura asociados no existen" });
                }

                // Calcular subtotal automáticamente
                facturasBoleto.Subtotal = facturasBoleto.Cantidad * facturasBoleto.PrecioUnitario;

                _context.FacturasBoletos.Add(facturasBoleto);

                await _context.SaveChangesAsync();

                // Actualizar el monto total de la factura
                await ActualizarMontoTotalFactura(facturasBoleto.IdFactura);

                return CreatedAtAction("GetFacturasBoleto",
                    new { id = facturasBoleto.IdFactura },
                    facturasBoleto);
            }
            catch (DbUpdateException ex)
            {
                if (FacturasBoletoExists(facturasBoleto.IdFactura))
                {
                    return Conflict(new { message = "Ya existe una factura de boleto con este ID" });
                }
                else
                {
                    return StatusCode(StatusCodes.Status500InternalServerError,
                        new { message = "Error al crear la factura de boleto", error = ex.Message });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Error al crear la factura de boleto", error = ex.Message });
            }
        }

        // DELETE: api/FacturasBoletoes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFacturasBoleto(int id)
        {
            try
            {
                var facturasBoleto = await _context.FacturasBoletos.FindAsync(id);
                if (facturasBoleto == null)
                {
                    return NotFound(new { message = $"Factura de boleto con ID {id} no encontrada" });
                }

                int idFactura = facturasBoleto.IdFactura;

                _context.FacturasBoletos.Remove(facturasBoleto);
                await _context.SaveChangesAsync();

                // Actualizar el monto total de la factura
                await ActualizarMontoTotalFactura(idFactura);

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al eliminar la factura de boleto con ID {id}", error = ex.Message });
            }
        }

        private bool FacturasBoletoExists(int id)
        {
            return _context.FacturasBoletos.Any(e => e.IdFactura == id);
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