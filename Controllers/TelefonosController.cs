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
    public class TelefonosController : ControllerBase
    {
        private readonly TuDbContext _context;

        public TelefonosController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/Telefonos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Telefono>>> GetTelefonos()
        {
            try
            {
                return await _context.Telefonos
                    .Include(t => t.IdPersonaNavigation)
                    .OrderBy(t => t.IdPersonaNavigation.Papellido)
                    .ThenBy(t => t.IdPersonaNavigation.Pnombre)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Error al recuperar los teléfonos", error = ex.Message });
            }
        }

        // GET: api/Telefonos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Telefono>> GetTelefono(int id)
        {
            try
            {
                var telefono = await _context.Telefonos
                    .Include(t => t.IdPersonaNavigation)
                    .FirstOrDefaultAsync(t => t.IdTelefono == id);

                if (telefono == null)
                {
                    return NotFound(new { message = $"Teléfono con ID {id} no encontrado" });
                }

                return telefono;
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al recuperar el teléfono con ID {id}", error = ex.Message });
            }
        }

        // GET: api/Telefonos/ByPersona/5
        [HttpGet("ByPersona/{personaId}")]
        public async Task<ActionResult<IEnumerable<Telefono>>> GetTelefonosByPersona(int personaId)
        {
            try
            {
                var telefonos = await _context.Telefonos
                    .Where(t => t.IdPersona == personaId)
                    .ToListAsync();

                if (!telefonos.Any())
                {
                    return NotFound(new { message = $"No se encontraron teléfonos para la persona con ID {personaId}" });
                }

                return telefonos;
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al recuperar teléfonos para la persona con ID {personaId}", error = ex.Message });
            }
        }

        // PUT: api/Telefonos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTelefono(int id, Telefono telefono)
        {
            try
            {
                if (id != telefono.IdTelefono)
                {
                    return BadRequest(new { message = "El ID en la URL no coincide con el ID en el cuerpo de la solicitud" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (string.IsNullOrWhiteSpace(telefono.Numero))
                {
                    return BadRequest(new { message = "El número de teléfono es requerido" });
                }

                // Validar que la persona exista
                var personaExists = await _context.Personas.AnyAsync(p => p.IdPersona == telefono.IdPersona);
                if (!personaExists)
                {
                    return BadRequest(new { message = "La persona asociada no existe" });
                }

                // Validar formato del número de teléfono (ejemplo básico)
                if (!EsNumeroTelefonoValido(telefono.Numero))
                {
                    return BadRequest(new { message = "El formato del número de teléfono no es válido" });
                }

                _context.Entry(telefono).State = EntityState.Modified;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TelefonoExists(id))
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
                    new { message = $"Error al actualizar el teléfono con ID {id}", error = ex.Message });
            }
        }

        // POST: api/Telefonos
        [HttpPost]
        public async Task<ActionResult<Telefono>> PostTelefono(Telefono telefono)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (string.IsNullOrWhiteSpace(telefono.Numero))
                {
                    return BadRequest(new { message = "El número de teléfono es requerido" });
                }

                // Validar que la persona exista
                var personaExists = await _context.Personas.AnyAsync(p => p.IdPersona == telefono.IdPersona);
                if (!personaExists)
                {
                    return BadRequest(new { message = "La persona asociada no existe" });
                }

                // Validar formato del número de teléfono
                if (!EsNumeroTelefonoValido(telefono.Numero))
                {
                    return BadRequest(new { message = "El formato del número de teléfono no es válido" });
                }

                // Validar que no exista el mismo número para la misma persona
                var telefonoExistente = await _context.Telefonos
                    .AnyAsync(t => t.IdPersona == telefono.IdPersona && t.Numero == telefono.Numero);

                if (telefonoExistente)
                {
                    return Conflict(new { message = "Este número de teléfono ya está registrado para esta persona" });
                }

                _context.Telefonos.Add(telefono);
                await _context.SaveChangesAsync();

                return CreatedAtAction("GetTelefono",
                    new { id = telefono.IdTelefono },
                    telefono);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Error al crear el teléfono", error = ex.Message });
            }
        }

        // DELETE: api/Telefonos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTelefono(int id)
        {
            try
            {
                var telefono = await _context.Telefonos.FindAsync(id);
                if (telefono == null)
                {
                    return NotFound(new { message = $"Teléfono con ID {id} no encontrado" });
                }

                _context.Telefonos.Remove(telefono);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al eliminar el teléfono con ID {id}", error = ex.Message });
            }
        }

        private bool TelefonoExists(int id)
        {
            return _context.Telefonos.Any(e => e.IdTelefono == id);
        }

        private bool EsNumeroTelefonoValido(string numero)
        {
            // Implementación básica de validación de número de teléfono
            // Puedes adaptar esto según tus necesidades específicas
            return !string.IsNullOrWhiteSpace(numero) && numero.All(char.IsDigit) && numero.Length >= 8;
        }
    }
}