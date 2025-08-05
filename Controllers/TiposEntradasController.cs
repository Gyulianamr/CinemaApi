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
    public class TiposEntradasController : ControllerBase
    {
        private readonly TuDbContext _context;

        public TiposEntradasController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/TiposEntradas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TiposEntrada>>> GetTiposEntradas()
        {
            try
            {
                return await _context.TiposEntradas
                    .Include(t => t.Boletos)
                    .OrderBy(t => t.Nombre)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Error al recuperar los tipos de entrada", error = ex.Message });
            }
        }

        // GET: api/TiposEntradas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TiposEntrada>> GetTiposEntrada(int id)
        {
            try
            {
                var tipoEntrada = await _context.TiposEntradas
                    .Include(t => t.Boletos)
                    .FirstOrDefaultAsync(t => t.IdTipoEntrada == id);

                if (tipoEntrada == null)
                {
                    return NotFound(new { message = $"Tipo de entrada con ID {id} no encontrado" });
                }

                return tipoEntrada;
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al recuperar el tipo de entrada con ID {id}", error = ex.Message });
            }
        }

        // GET: api/TiposEntradas/5/Boletos
        [HttpGet("{id}/Boletos")]
        public async Task<ActionResult<IEnumerable<Boleto>>> GetBoletosPorTipoEntrada(int id)
        {
            try
            {
                var tipoEntrada = await _context.TiposEntradas
                    .Include(t => t.Boletos)
                    .FirstOrDefaultAsync(t => t.IdTipoEntrada == id);

                if (tipoEntrada == null)
                {
                    return NotFound(new { message = $"Tipo de entrada con ID {id} no encontrado" });
                }

                return Ok(tipoEntrada.Boletos);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al recuperar los boletos para el tipo de entrada con ID {id}", error = ex.Message });
            }
        }

        // PUT: api/TiposEntradas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTiposEntrada(int id, TiposEntrada tiposEntrada)
        {
            try
            {
                if (id != tiposEntrada.IdTipoEntrada)
                {
                    return BadRequest(new { message = "El ID en la URL no coincide con el ID en el cuerpo de la solicitud" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (string.IsNullOrWhiteSpace(tiposEntrada.Nombre))
                {
                    return BadRequest(new { message = "El nombre del tipo de entrada es requerido" });
                }

                if (tiposEntrada.PrecioBase <= 0)
                {
                    return BadRequest(new { message = "El precio base debe ser mayor que cero" });
                }

                // Validar nombre único
                var nombreExiste = await _context.TiposEntradas
                    .AnyAsync(t => t.Nombre.ToLower() == tiposEntrada.Nombre.ToLower() && t.IdTipoEntrada != id);

                if (nombreExiste)
                {
                    return Conflict(new { message = "Ya existe un tipo de entrada con ese nombre" });
                }

                _context.Entry(tiposEntrada).State = EntityState.Modified;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TiposEntradaExists(id))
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
                    new { message = $"Error al actualizar el tipo de entrada con ID {id}", error = ex.Message });
            }
        }

        // POST: api/TiposEntradas
        [HttpPost]
        public async Task<ActionResult<TiposEntrada>> PostTiposEntrada(TiposEntrada tiposEntrada)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (string.IsNullOrWhiteSpace(tiposEntrada.Nombre))
                {
                    return BadRequest(new { message = "El nombre del tipo de entrada es requerido" });
                }

                if (tiposEntrada.PrecioBase <= 0)
                {
                    return BadRequest(new { message = "El precio base debe ser mayor que cero" });
                }

                // Validar nombre único
                var nombreExiste = await _context.TiposEntradas
                    .AnyAsync(t => t.Nombre.ToLower() == tiposEntrada.Nombre.ToLower());

                if (nombreExiste)
                {
                    return Conflict(new { message = "Ya existe un tipo de entrada con ese nombre" });
                }

                _context.TiposEntradas.Add(tiposEntrada);
                await _context.SaveChangesAsync();

                return CreatedAtAction("GetTiposEntrada",
                    new { id = tiposEntrada.IdTipoEntrada },
                    tiposEntrada);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Error al crear el tipo de entrada", error = ex.Message });
            }
        }

        // DELETE: api/TiposEntradas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTiposEntrada(int id)
        {
            try
            {
                var tiposEntrada = await _context.TiposEntradas
                    .Include(t => t.Boletos)
                    .FirstOrDefaultAsync(t => t.IdTipoEntrada == id);

                if (tiposEntrada == null)
                {
                    return NotFound(new { message = $"Tipo de entrada con ID {id} no encontrado" });
                }

                if (tiposEntrada.Boletos.Any())
                {
                    return BadRequest(new
                    {
                        message = "No se puede eliminar el tipo de entrada porque tiene boletos asociados",
                        boletosAsociados = tiposEntrada.Boletos.Count
                    });
                }

                _context.TiposEntradas.Remove(tiposEntrada);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al eliminar el tipo de entrada con ID {id}", error = ex.Message });
            }
        }

        private bool TiposEntradaExists(int id)
        {
            return _context.TiposEntradas.Any(e => e.IdTipoEntrada == id);
        }
    }
}