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
    public class SalasController : ControllerBase
    {
        private readonly TuDbContext _context;

        public SalasController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/Salas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Sala>>> GetSalas()
        {
            return await _context.Salas
                .Include(s => s.IdTipoSalaNavigation)
                .Include(s => s.IdFormatoNavigation)
                .ToListAsync();
        }

        // GET: api/Salas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Sala>> GetSala(int id)
        {
            var sala = await _context.Salas
                .Include(s => s.IdTipoSalaNavigation)
                .Include(s => s.IdFormatoNavigation)
                .FirstOrDefaultAsync(s => s.IdSala == id);

            if (sala == null)
            {
                return NotFound();
            }

            return sala;
        }

        // PUT: api/Salas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSala(int id, Sala sala)
        {
            if (id != sala.IdSala)
            {
                return BadRequest("The provided ID does not match the Sala ID.");
            }

            // Validate required fields
            if (string.IsNullOrWhiteSpace(sala.NumeroSala))
            {
                return BadRequest("NumeroSala is required.");
            }

            // Validate related entities
            if (!await _context.TiposSalas.AnyAsync(ts => ts.IdTipoSala == sala.IdTipoSala))
            {
                return BadRequest("Invalid IdTipoSala.");
            }

            if (!await _context.FormatosPeliculas.AnyAsync(fp => fp.IdFormato == sala.IdFormato))
            {
                return BadRequest("Invalid IdFormato.");
            }

            // Validate business logic
            if (sala.Capacidad <= 0)
            {
                return BadRequest("Capacidad must be greater than zero.");
            }

            // Check for duplicate NumeroSala (excluding current Sala)
            if (await _context.Salas.AnyAsync(s => s.NumeroSala == sala.NumeroSala && s.IdSala != id))
            {
                return Conflict("A Sala with this NumeroSala already exists.");
            }

            // Prevent overposting by explicitly setting properties
            var existingSala = await _context.Salas.FindAsync(id);
            if (existingSala == null)
            {
                return NotFound();
            }

            existingSala.NumeroSala = sala.NumeroSala;
            existingSala.IdTipoSala = sala.IdTipoSala;
            existingSala.IdFormato = sala.IdFormato;
            existingSala.Capacidad = sala.Capacidad;

            _context.Entry(existingSala).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SalaExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // POST: api/Salas
        [HttpPost]
        public async Task<ActionResult<Sala>> PostSala(Sala sala)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(sala.NumeroSala))
            {
                return BadRequest("NumeroSala is required.");
            }

            // Validate related entities
            if (!await _context.TiposSalas.AnyAsync(ts => ts.IdTipoSala == sala.IdTipoSala))
            {
                return BadRequest("Invalid IdTipoSala.");
            }

            if (!await _context.FormatosPeliculas.AnyAsync(fp => fp.IdFormato == sala.IdFormato))
            {
                return BadRequest("Invalid IdFormato.");
            }

            // Validate business logic
            if (sala.Capacidad <= 0)
            {
                return BadRequest("Capacidad must be greater than zero.");
            }

            // Check for duplicate NumeroSala
            if (await _context.Salas.AnyAsync(s => s.NumeroSala == sala.NumeroSala))
            {
                return Conflict("A Sala with this NumeroSala already exists.");
            }

            _context.Salas.Add(sala);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (SalaExists(sala.IdSala))
                {
                    return Conflict();
                }
                throw;
            }

            return CreatedAtAction(nameof(GetSala), new { id = sala.IdSala }, sala);
        }

        // DELETE: api/Salas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSala(int id)
        {
            var sala = await _context.Salas.FindAsync(id);
            if (sala == null)
            {
                return NotFound();
            }

            // Check for dependent records
            if (await _context.Butacas.AnyAsync(b => b.IdSala == id))
            {
                return BadRequest("Cannot delete Sala with associated Butacas.");
            }

            if (await _context.Carteleras.AnyAsync(c => c.IdSala == id))
            {
                return BadRequest("Cannot delete Sala with associated Carteleras.");
            }

            _context.Salas.Remove(sala);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool SalaExists(int id)
        {
            return _context.Salas.Any(e => e.IdSala == id);
        }
    }
}
