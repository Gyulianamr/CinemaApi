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
    public class PromocionesController : ControllerBase
    {
        private readonly TuDbContext _context;

        public PromocionesController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/Promociones
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Promocione>>> GetPromociones(bool? activas = null)
        {
            try
            {
                IQueryable<Promocione> query = _context.Promociones
                    .Include(p => p.PromocionesBoletos)
                    .ThenInclude(pb => pb.IdBoletoNavigation);

                if (activas.HasValue)
                {
                    var hoy = DateOnly.FromDateTime(DateTime.Today);
                    query = activas.Value
                        ? query.Where(p => p.FechaInicio <= hoy && p.FechaFin >= hoy)
                        : query.Where(p => p.FechaInicio > hoy || p.FechaFin < hoy);
                }

                return await query.OrderBy(p => p.Nombre).ToListAsync();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Error al recuperar las promociones", error = ex.Message });
            }
        }

        // GET: api/Promociones/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Promocione>> GetPromocione(int id)
        {
            try
            {
                var promocione = await _context.Promociones
                    .Include(p => p.PromocionesBoletos)
                    .ThenInclude(pb => pb.IdBoletoNavigation)
                    .FirstOrDefaultAsync(p => p.IdPromocion == id);

                if (promocione == null)
                {
                    return NotFound(new { message = $"Promoción con ID {id} no encontrada" });
                }

                return promocione;
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al recuperar la promoción con ID {id}", error = ex.Message });
            }
        }

        // GET: api/Promociones/5/Boletos
        [HttpGet("{id}/Boletos")]
        public async Task<ActionResult<IEnumerable<PromocionesBoleto>>> GetBoletosPorPromocion(int id)
        {
            try
            {
                var promocion = await _context.Promociones
                    .Include(p => p.PromocionesBoletos)
                    .ThenInclude(pb => pb.IdBoletoNavigation)
                    .FirstOrDefaultAsync(p => p.IdPromocion == id);

                if (promocion == null)
                {
                    return NotFound(new { message = $"Promoción con ID {id} no encontrada" });
                }

                return Ok(promocion.PromocionesBoletos);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al recuperar los boletos de la promoción con ID {id}", error = ex.Message });
            }
        }

        // PUT: api/Promociones/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPromocione(int id, Promocione promocione)
        {
            try
            {
                if (id != promocione.IdPromocion)
                {
                    return BadRequest(new { message = "El ID en la URL no coincide con el ID en el cuerpo de la solicitud" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (string.IsNullOrWhiteSpace(promocione.Nombre))
                {
                    return BadRequest(new { message = "El nombre de la promoción es requerido" });
                }

                if (promocione.FechaFin < promocione.FechaInicio)
                {
                    return BadRequest(new { message = "La fecha de fin no puede ser anterior a la fecha de inicio" });
                }

                // Validar nombre único
                var nombreExiste = await _context.Promociones
                    .AnyAsync(p => p.Nombre.ToLower() == promocione.Nombre.ToLower() && p.IdPromocion != id);

                if (nombreExiste)
                {
                    return Conflict(new { message = "Ya existe una promoción con ese nombre" });
                }

                _context.Entry(promocione).State = EntityState.Modified;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PromocioneExists(id))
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
                    new { message = $"Error al actualizar la promoción con ID {id}", error = ex.Message });
            }
        }

        // POST: api/Promociones
        [HttpPost]
        public async Task<ActionResult<Promocione>> PostPromocione(Promocione promocione)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (string.IsNullOrWhiteSpace(promocione.Nombre))
                {
                    return BadRequest(new { message = "El nombre de la promoción es requerido" });
                }

                if (promocione.FechaFin < promocione.FechaInicio)
                {
                    return BadRequest(new { message = "La fecha de fin no puede ser anterior a la fecha de inicio" });
                }

                // Validar nombre único
                var nombreExiste = await _context.Promociones
                    .AnyAsync(p => p.Nombre.ToLower() == promocione.Nombre.ToLower());

                if (nombreExiste)
                {
                    return Conflict(new { message = "Ya existe una promoción con ese nombre" });
                }

                _context.Promociones.Add(promocione);
                await _context.SaveChangesAsync();

                return CreatedAtAction("GetPromocione",
                    new { id = promocione.IdPromocion },
                    promocione);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Error al crear la promoción", error = ex.Message });
            }
        }

        // DELETE: api/Promociones/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePromocione(int id)
        {
            try
            {
                var promocione = await _context.Promociones
                    .Include(p => p.PromocionesBoletos)
                    .FirstOrDefaultAsync(p => p.IdPromocion == id);

                if (promocione == null)
                {
                    return NotFound(new { message = $"Promoción con ID {id} no encontrada" });
                }

                if (promocione.PromocionesBoletos.Any())
                {
                    return BadRequest(new
                    {
                        message = "No se puede eliminar la promoción porque tiene boletos asociados",
                        boletosAsociados = promocione.PromocionesBoletos.Select(pb => pb.IdBoleto)
                    });
                }

                _context.Promociones.Remove(promocione);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al eliminar la promoción con ID {id}", error = ex.Message });
            }
        }

        private bool PromocioneExists(int id)
        {
            return _context.Promociones.Any(e => e.IdPromocion == id);
        }
    }
}