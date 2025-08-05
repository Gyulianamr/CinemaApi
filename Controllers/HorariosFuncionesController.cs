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
    public class HorariosFuncionesController : ControllerBase
    {
        private readonly TuDbContext _context;

        public HorariosFuncionesController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/HorariosFunciones
        [HttpGet]
        public async Task<ActionResult<IEnumerable<HorariosFuncione>>> GetHorariosFunciones()
        {
            return await _context.HorariosFunciones
                .Include(hf => hf.IdFuncionNavigation)
                .ThenInclude(f => f.IdCarteleraNavigation)
                .Include(hf => hf.IdFuncionNavigation.IdIdiomaNavigation)
                .ToListAsync();
        }

        // GET: api/HorariosFunciones/5
        [HttpGet("{id}")]
        public async Task<ActionResult<HorariosFuncione>> GetHorariosFuncione(int id)
        {
            var horariosFuncione = await _context.HorariosFunciones
                .Include(hf => hf.IdFuncionNavigation)
                .ThenInclude(f => f.IdCarteleraNavigation)
                .Include(hf => hf.IdFuncionNavigation.IdIdiomaNavigation)
                .FirstOrDefaultAsync(hf => hf.IdHorarioFuncion == id);

            if (horariosFuncione == null)
            {
                return NotFound();
            }

            return horariosFuncione;
        }

        // PUT: api/HorariosFunciones/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutHorariosFuncione(int id, HorariosFuncione horariosFuncione)
        {
            if (id != horariosFuncione.IdHorarioFuncion)
            {
                return BadRequest("The provided ID does not match the HorariosFuncione ID.");
            }

            // Validate related entities
            if (!await _context.Funciones.AnyAsync(f => f.IdFuncion == horariosFuncione.IdFuncion))
            {
                return BadRequest("Invalid Funcion ID.");
            }

            // Validate business logic
            if (horariosFuncione.HoraInicio >= horariosFuncione.HoraFin)
            {
                return BadRequest("HoraInicio must be earlier than HoraFin.");
            }

            // Prevent overposting by explicitly setting properties
            var existingHorariosFuncione = await _context.HorariosFunciones.FindAsync(id);
            if (existingHorariosFuncione == null)
            {
                return NotFound();
            }

            existingHorariosFuncione.IdFuncion = horariosFuncione.IdFuncion;
            existingHorariosFuncione.Fecha = horariosFuncione.Fecha;
            existingHorariosFuncione.HoraInicio = horariosFuncione.HoraInicio;
            existingHorariosFuncione.HoraFin = horariosFuncione.HoraFin;

            _context.Entry(existingHorariosFuncione).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!HorariosFuncioneExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // POST: api/HorariosFunciones
        [HttpPost]
        public async Task<ActionResult<HorariosFuncione>> PostHorariosFuncione(HorariosFuncione horariosFuncione)
        {
            // Validate related entities
            if (!await _context.Funciones.AnyAsync(f => f.IdFuncion == horariosFuncione.IdFuncion))
            {
                return BadRequest("Invalid Funcion ID.");
            }

            // Validate business logic
            if (horariosFuncione.HoraInicio >= horariosFuncione.HoraFin)
            {
                return BadRequest("HoraInicio must be earlier than HoraFin.");
            }

            if (horariosFuncione.Fecha < DateOnly.FromDateTime(DateTime.Today))
            {
                return BadRequest("Fecha cannot be in the past.");
            }

            _context.HorariosFunciones.Add(horariosFuncione);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (HorariosFuncioneExists(horariosFuncione.IdHorarioFuncion))
                {
                    return Conflict();
                }
                throw;
            }

            return CreatedAtAction(nameof(GetHorariosFuncione), new { id = horariosFuncione.IdHorarioFuncion }, horariosFuncione);
        }

        // DELETE: api/HorariosFunciones/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHorariosFuncione(int id)
        {
            var horariosFuncione = await _context.HorariosFunciones.FindAsync(id);
            if (horariosFuncione == null)
            {
                return NotFound();
            }

            // Optional: Check if there are dependent records (e.g., Boletos) before deletion
            if (await _context.Boletos.AnyAsync(b => b.IdFuncion == horariosFuncione.IdFuncion))
            {
                return BadRequest("Cannot delete HorariosFuncione with associated Boletos.");
            }

            _context.HorariosFunciones.Remove(horariosFuncione);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool HorariosFuncioneExists(int id)
        {
            return _context.HorariosFunciones.Any(e => e.IdHorarioFuncion == id);
        }
    }
}