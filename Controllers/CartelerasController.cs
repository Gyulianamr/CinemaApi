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
    public class CartelerasController : ControllerBase
    {
        private readonly TuDbContext _context;

        public CartelerasController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/Carteleras
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cartelera>>> GetCarteleras()
        {
            return await _context.Carteleras
                .Include(c => c.IdPeliculaNavigation)
                .Include(c => c.IdSalaNavigation)
                .Include(c => c.IdFormatoNavigation)
                .ToListAsync();
        }

        // GET: api/Carteleras/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Cartelera>> GetCartelera(int id)
        {
            var cartelera = await _context.Carteleras
                .Include(c => c.IdPeliculaNavigation)
                .Include(c => c.IdSalaNavigation)
                .Include(c => c.IdFormatoNavigation)
                .FirstOrDefaultAsync(c => c.IdCartelera == id);

            if (cartelera == null)
            {
                return NotFound(new { Message = $"No se encontró la cartelera con ID {id}" });
            }

            return cartelera;
        }

        // POST: api/Carteleras
        [HttpPost]
        public async Task<ActionResult<Cartelera>> PostCartelera([FromBody] Cartelera cartelera)
        {
            // Validaciones básicas
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validar fechas
            if (cartelera.FechaInicio > cartelera.FechaFin)
            {
                return BadRequest(new { Message = "La fecha de inicio no puede ser posterior a la fecha fin" });
            }

            try
            {
                _context.Carteleras.Add(cartelera);
                await _context.SaveChangesAsync();

                return CreatedAtAction("GetCartelera", new { id = cartelera.IdCartelera }, cartelera);
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, new
                {
                    Message = "Error al crear la cartelera",
                    Detail = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        // PUT: api/Carteleras/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCartelera(int id, [FromBody] Cartelera cartelera)
        {
            if (id != cartelera.IdCartelera)
            {
                return BadRequest(new { Message = "ID de la cartelera no coincide" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validar fechas
            if (cartelera.FechaInicio > cartelera.FechaFin)
            {
                return BadRequest(new { Message = "La fecha de inicio no puede ser posterior a la fecha fin" });
            }

            _context.Entry(cartelera).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CarteleraExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, new
                {
                    Message = "Error al actualizar la cartelera",
                    Detail = ex.InnerException?.Message ?? ex.Message
                });
            }

            return NoContent();
        }

        // DELETE: api/Carteleras/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCartelera(int id)
        {
            var cartelera = await _context.Carteleras
                .Include(c => c.Funciones)
                .FirstOrDefaultAsync(c => c.IdCartelera == id);

            if (cartelera == null)
            {
                return NotFound(new { Message = $"No se encontró la cartelera con ID {id}" });
            }

            // Validar si tiene funciones asociadas
            if (cartelera.Funciones.Any())
            {
                return BadRequest(new
                {
                    Message = "No se puede eliminar la cartelera porque tiene funciones asociadas",
                    FuncionesAsociadas = cartelera.Funciones.Count
                });
            }

            try
            {
                _context.Carteleras.Remove(cartelera);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, new
                {
                    Message = "Error al eliminar la cartelera",
                    Detail = ex.InnerException?.Message ?? ex.Message
                });
            }
        }

        // GET: api/Carteleras/5/funciones
        [HttpGet("{id}/funciones")]
        public async Task<ActionResult<IEnumerable<Funcione>>> GetFuncionesPorCartelera(int id)
        {
            var cartelera = await _context.Carteleras
                .Include(c => c.Funciones)
                .ThenInclude(f => f.IdIdiomaNavigation)
                .FirstOrDefaultAsync(c => c.IdCartelera == id);

            if (cartelera == null)
            {
                return NotFound();
            }

            return Ok(cartelera.Funciones);
        }

        private bool CarteleraExists(int id)
        {
            return _context.Carteleras.Any(e => e.IdCartelera == id);
        }
    }
}