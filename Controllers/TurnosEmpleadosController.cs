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
    public class TurnosEmpleadosController : ControllerBase
    {
        private readonly TuDbContext _context;

        public TurnosEmpleadosController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/TurnosEmpleados
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TurnosEmpleado>>> GetTurnosEmpleados([FromQuery] int? empleadoId = null, [FromQuery] DateOnly? fecha = null)
        {
            try
            {
                IQueryable<TurnosEmpleado> query = _context.TurnosEmpleados
                    .Include(t => t.IdEmpleadoNavigation)
                    .OrderBy(t => t.Fecha)
                    .ThenBy(t => t.HoraInicio);

                // Filtrar por empleado si se especifica
                if (empleadoId.HasValue)
                {
                    query = query.Where(t => t.IdEmpleado == empleadoId.Value);
                }

                // Filtrar por fecha si se especifica
                if (fecha.HasValue)
                {
                    query = query.Where(t => t.Fecha == fecha.Value);
                }

                return await query.ToListAsync();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Error al recuperar los turnos de empleados", error = ex.Message });
            }
        }

        // GET: api/TurnosEmpleados/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TurnosEmpleado>> GetTurnosEmpleado(int id)
        {
            try
            {
                var turnoEmpleado = await _context.TurnosEmpleados
                    .Include(t => t.IdEmpleadoNavigation)
                    .FirstOrDefaultAsync(t => t.IdTurno == id);

                if (turnoEmpleado == null)
                {
                    return NotFound(new { message = $"Turno de empleado con ID {id} no encontrado" });
                }

                return turnoEmpleado;
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al recuperar el turno de empleado con ID {id}", error = ex.Message });
            }
        }

        // GET: api/TurnosEmpleados/Empleado/5
        [HttpGet("Empleado/{empleadoId}")]
        public async Task<ActionResult<IEnumerable<TurnosEmpleado>>> GetTurnosByEmpleado(int empleadoId)
        {
            try
            {
                var turnos = await _context.TurnosEmpleados
                    .Where(t => t.IdEmpleado == empleadoId)
                    .OrderBy(t => t.Fecha)
                    .ThenBy(t => t.HoraInicio)
                    .ToListAsync();

                if (!turnos.Any())
                {
                    return NotFound(new { message = $"No se encontraron turnos para el empleado con ID {empleadoId}" });
                }

                return turnos;
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al recuperar los turnos del empleado con ID {empleadoId}", error = ex.Message });
            }
        }

        // PUT: api/TurnosEmpleados/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTurnosEmpleado(int id, TurnosEmpleado turnosEmpleado)
        {
            try
            {
                if (id != turnosEmpleado.IdTurno)
                {
                    return BadRequest(new { message = "El ID en la URL no coincide con el ID en el cuerpo de la solicitud" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Validar que el empleado exista
                var empleadoExists = await _context.Empleados.AnyAsync(e => e.IdEmpleado == turnosEmpleado.IdEmpleado);
                if (!empleadoExists)
                {
                    return BadRequest(new { message = "El empleado asociado no existe" });
                }

                // Validar que la hora de fin sea posterior a la hora de inicio
                if (turnosEmpleado.HoraFin <= turnosEmpleado.HoraInicio)
                {
                    return BadRequest(new { message = "La hora de fin debe ser posterior a la hora de inicio" });
                }

                // Validar que no haya solapamiento de turnos
                var turnoSolapado = await _context.TurnosEmpleados
                    .AnyAsync(t => t.IdEmpleado == turnosEmpleado.IdEmpleado &&
                                  t.Fecha == turnosEmpleado.Fecha &&
                                  t.IdTurno != turnosEmpleado.IdTurno &&
                                  ((t.HoraInicio <= turnosEmpleado.HoraInicio && t.HoraFin > turnosEmpleado.HoraInicio) ||
                                   (t.HoraInicio < turnosEmpleado.HoraFin && t.HoraFin >= turnosEmpleado.HoraFin) ||
                                   (t.HoraInicio >= turnosEmpleado.HoraInicio && t.HoraFin <= turnosEmpleado.HoraFin)));

                if (turnoSolapado)
                {
                    return Conflict(new { message = "El turno se solapa con otro turno existente para este empleado" });
                }

                _context.Entry(turnosEmpleado).State = EntityState.Modified;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TurnosEmpleadoExists(id))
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
                    new { message = $"Error al actualizar el turno de empleado con ID {id}", error = ex.Message });
            }
        }

        // POST: api/TurnosEmpleados
        [HttpPost]
        public async Task<ActionResult<TurnosEmpleado>> PostTurnosEmpleado(TurnosEmpleado turnosEmpleado)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Validar que el empleado exista
                var empleadoExists = await _context.Empleados.AnyAsync(e => e.IdEmpleado == turnosEmpleado.IdEmpleado);
                if (!empleadoExists)
                {
                    return BadRequest(new { message = "El empleado asociado no existe" });
                }

                // Validar que la hora de fin sea posterior a la hora de inicio
                if (turnosEmpleado.HoraFin <= turnosEmpleado.HoraInicio)
                {
                    return BadRequest(new { message = "La hora de fin debe ser posterior a la hora de inicio" });
                }

                // Validar que no haya solapamiento de turnos
                var turnoSolapado = await _context.TurnosEmpleados
                    .AnyAsync(t => t.IdEmpleado == turnosEmpleado.IdEmpleado &&
                                  t.Fecha == turnosEmpleado.Fecha &&
                                  ((t.HoraInicio <= turnosEmpleado.HoraInicio && t.HoraFin > turnosEmpleado.HoraInicio) ||
                                   (t.HoraInicio < turnosEmpleado.HoraFin && t.HoraFin >= turnosEmpleado.HoraFin) ||
                                   (t.HoraInicio >= turnosEmpleado.HoraInicio && t.HoraFin <= turnosEmpleado.HoraFin)));

                if (turnoSolapado)
                {
                    return Conflict(new { message = "El turno se solapa con otro turno existente para este empleado" });
                }

                _context.TurnosEmpleados.Add(turnosEmpleado);
                await _context.SaveChangesAsync();

                return CreatedAtAction("GetTurnosEmpleado",
                    new { id = turnosEmpleado.IdTurno },
                    turnosEmpleado);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Error al crear el turno de empleado", error = ex.Message });
            }
        }

        // DELETE: api/TurnosEmpleados/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTurnosEmpleado(int id)
        {
            try
            {
                var turnosEmpleado = await _context.TurnosEmpleados.FindAsync(id);
                if (turnosEmpleado == null)
                {
                    return NotFound(new { message = $"Turno de empleado con ID {id} no encontrado" });
                }

                _context.TurnosEmpleados.Remove(turnosEmpleado);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al eliminar el turno de empleado con ID {id}", error = ex.Message });
            }
        }

        private bool TurnosEmpleadoExists(int id)
        {
            return _context.TurnosEmpleados.Any(e => e.IdTurno == id);
        }
    }
}