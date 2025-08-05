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
    public class PromocionesBoletosController : ControllerBase
    {
        private readonly TuDbContext _context;

        public PromocionesBoletosController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/PromocionesBoletos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PromocionesBoleto>>> GetPromocionesBoletos()
        {
            try
            {
                return await _context.PromocionesBoletos
                    .Include(pb => pb.IdBoletoNavigation)
                    .Include(pb => pb.IdPromocionNavigation)
                    .OrderBy(pb => pb.IdPromocionBoleto)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Error al recuperar las relaciones promoción-boleto", error = ex.Message });
            }
        }

        // GET: api/PromocionesBoletos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PromocionesBoleto>> GetPromocionesBoleto(int id)
        {
            try
            {
                var promocionBoleto = await _context.PromocionesBoletos
                    .Include(pb => pb.IdBoletoNavigation)
                    .Include(pb => pb.IdPromocionNavigation)
                    .FirstOrDefaultAsync(pb => pb.IdPromocionBoleto == id);

                if (promocionBoleto == null)
                {
                    return NotFound(new { message = $"Relación promoción-boleto con ID {id} no encontrada" });
                }

                return promocionBoleto;
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al recuperar la relación promoción-boleto con ID {id}", error = ex.Message });
            }
        }

        // GET: api/PromocionesBoletos/ByBoleto/5
        [HttpGet("ByBoleto/{boletoId}")]
        public async Task<ActionResult<IEnumerable<PromocionesBoleto>>> GetPromocionesByBoleto(int boletoId)
        {
            try
            {
                var promociones = await _context.PromocionesBoletos
                    .Include(pb => pb.IdPromocionNavigation)
                    .Where(pb => pb.IdBoleto == boletoId)
                    .ToListAsync();

                if (!promociones.Any())
                {
                    return NotFound(new { message = $"No se encontraron promociones para el boleto con ID {boletoId}" });
                }

                return promociones;
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al recuperar promociones para el boleto con ID {boletoId}", error = ex.Message });
            }
        }

        // GET: api/PromocionesBoletos/ByPromocion/5
        [HttpGet("ByPromocion/{promocionId}")]
        public async Task<ActionResult<IEnumerable<PromocionesBoleto>>> GetBoletosByPromocion(int promocionId)
        {
            try
            {
                var boletos = await _context.PromocionesBoletos
                    .Include(pb => pb.IdBoletoNavigation)
                    .Where(pb => pb.IdPromocion == promocionId)
                    .ToListAsync();

                if (!boletos.Any())
                {
                    return NotFound(new { message = $"No se encontraron boletos para la promoción con ID {promocionId}" });
                }

                return boletos;
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al recuperar boletos para la promoción con ID {promocionId}", error = ex.Message });
            }
        }

        // PUT: api/PromocionesBoletos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPromocionesBoleto(int id, PromocionesBoleto promocionesBoleto)
        {
            try
            {
                if (id != promocionesBoleto.IdPromocionBoleto)
                {
                    return BadRequest(new { message = "El ID en la URL no coincide con el ID en el cuerpo de la solicitud" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Validar que existan las entidades relacionadas
                var boletoExists = await _context.Boletos.AnyAsync(b => b.IdBoleto == promocionesBoleto.IdBoleto);
                var promocionExists = await _context.Promociones.AnyAsync(p => p.IdPromocion == promocionesBoleto.IdPromocion);

                if (!boletoExists || !promocionExists)
                {
                    return BadRequest(new { message = "El boleto o la promoción asociados no existen" });
                }

                // Validar que la promoción esté vigente
                var hoy = DateOnly.FromDateTime(DateTime.Today);
                var promocion = await _context.Promociones.FindAsync(promocionesBoleto.IdPromocion);
                if (promocion.FechaInicio > hoy || promocion.FechaFin < hoy)
                {
                    return BadRequest(new { message = "La promoción no está vigente" });
                }

                // Calcular descuento si no se proporcionó
                if (promocionesBoleto.DescuentoAplicado == null && promocion.PorcentajeDescuento != null)
                {
                    var boleto = await _context.Boletos.FindAsync(promocionesBoleto.IdBoleto);
                    promocionesBoleto.DescuentoAplicado = boleto.Precio * promocion.PorcentajeDescuento / 100;
                }

                _context.Entry(promocionesBoleto).State = EntityState.Modified;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PromocionesBoletoExists(id))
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
                    new { message = $"Error al actualizar la relación promoción-boleto con ID {id}", error = ex.Message });
            }
        }

        // POST: api/PromocionesBoletos
        [HttpPost]
        public async Task<ActionResult<PromocionesBoleto>> PostPromocionesBoleto(PromocionesBoleto promocionesBoleto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Validar que existan las entidades relacionadas
                var boletoExists = await _context.Boletos.AnyAsync(b => b.IdBoleto == promocionesBoleto.IdBoleto);
                var promocionExists = await _context.Promociones.AnyAsync(p => p.IdPromocion == promocionesBoleto.IdPromocion);

                if (!boletoExists || !promocionExists)
                {
                    return BadRequest(new { message = "El boleto o la promoción asociados no existen" });
                }

                // Validar que no exista ya esta relación
                var relacionExistente = await _context.PromocionesBoletos
                    .AnyAsync(pb => pb.IdBoleto == promocionesBoleto.IdBoleto && pb.IdPromocion == promocionesBoleto.IdPromocion);

                if (relacionExistente)
                {
                    return Conflict(new { message = "Esta combinación de boleto y promoción ya existe" });
                }

                // Validar que la promoción esté vigente
                var hoy = DateOnly.FromDateTime(DateTime.Today);
                var promocion = await _context.Promociones.FindAsync(promocionesBoleto.IdPromocion);
                if (promocion.FechaInicio > hoy || promocion.FechaFin < hoy)
                {
                    return BadRequest(new { message = "La promoción no está vigente" });
                }

                // Calcular descuento si no se proporcionó
                if (promocionesBoleto.DescuentoAplicado == null && promocion.PorcentajeDescuento != null)
                {
                    var boleto = await _context.Boletos.FindAsync(promocionesBoleto.IdBoleto);
                    promocionesBoleto.DescuentoAplicado = boleto.Precio * promocion.PorcentajeDescuento / 100;
                }

                _context.PromocionesBoletos.Add(promocionesBoleto);
                await _context.SaveChangesAsync();

                return CreatedAtAction("GetPromocionesBoleto",
                    new { id = promocionesBoleto.IdPromocionBoleto },
                    promocionesBoleto);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Error al crear la relación promoción-boleto", error = ex.Message });
            }
        }

        // DELETE: api/PromocionesBoletos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePromocionesBoleto(int id)
        {
            try
            {
                var promocionBoleto = await _context.PromocionesBoletos.FindAsync(id);
                if (promocionBoleto == null)
                {
                    return NotFound(new { message = $"Relación promoción-boleto con ID {id} no encontrada" });
                }

                _context.PromocionesBoletos.Remove(promocionBoleto);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al eliminar la relación promoción-boleto con ID {id}", error = ex.Message });
            }
        }

        private bool PromocionesBoletoExists(int id)
        {
            return _context.PromocionesBoletos.Any(e => e.IdPromocionBoleto == id);
        }
    }
}