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
    public class EmpleadosController : ControllerBase
    {
        private readonly TuDbContext _context;

        public EmpleadosController(TuDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetEmpleados()
        {
            var empleados = await (from e in _context.Empleados
                                   join p in _context.Personas on e.IdPersona equals p.IdPersona
                                   select new
                                   {
                                       e.IdEmpleado,
                                       e.Puesto,
                                       e.Salario,
                                       e.FechaContratacion,
                                       NombrePersona = p.Pnombre + " " + p.Papellido,

                                       Departamentos = (from ed in _context.EmpleadosDepartamentos
                                                        join d in _context.Departamentos on ed.IdDepartamento equals d.IdDepartamento
                                                        where ed.IdEmpleado == e.IdEmpleado
                                                        select d.Nombre).ToList(),

                                       Turnos = (from te in _context.TurnosEmpleados
                                                 where te.IdEmpleado == e.IdEmpleado
                                                 select new
                                                 {
                                                     te.Fecha,
                                                     te.HoraInicio,
                                                     te.HoraFin
                                                 }).ToList()
                                   }).ToListAsync();

            return Ok(empleados);
        }




        // GET: api/Empleados/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Empleado>> GetEmpleado(int id)
        {
            var empleado = await _context.Empleados
                .Include(e => e.IdPersonaNavigation)
                .FirstOrDefaultAsync(e => e.IdEmpleado == id);

            if (empleado == null)
            {
                return NotFound();
            }

            return empleado;
        }

        // PUT: api/Empleados/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEmpleado(int id, Empleado empleado)
        {
            if (id != empleado.IdEmpleado)
            {
                return BadRequest();
            }

            // Validar que la persona exista
            if (!_context.Personas.Any(p => p.IdPersona == empleado.IdPersona))
            {
                return BadRequest("La persona especificada no existe.");
            }

            _context.Entry(empleado).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmpleadoExists(id))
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

        // POST: api/Empleados
        [HttpPost]
        public async Task<ActionResult<Empleado>> PostEmpleado(Empleado empleado)
        {
            // Validar que la persona exista
            if (!_context.Personas.Any(p => p.IdPersona == empleado.IdPersona))
            {
                return BadRequest("La persona especificada no existe.");
            }

            empleado.FechaContratacion = DateOnly.FromDateTime(DateTime.Now);

            _context.Empleados.Add(empleado);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetEmpleado", new { id = empleado.IdEmpleado }, empleado);
        }

        // DELETE: api/Empleados/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmpleado(int id)
        {
            var empleado = await _context.Empleados.FindAsync(id);
            if (empleado == null)
            {
                return NotFound();
            }

            _context.Empleados.Remove(empleado);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool EmpleadoExists(int id)
        {
            return _context.Empleados.Any(e => e.IdEmpleado == id);
        }
    }
}
