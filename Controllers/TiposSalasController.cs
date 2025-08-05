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
    public class TiposSalasController : ControllerBase
    {
        private readonly TuDbContext _context;

        public TiposSalasController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/TiposSalas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TiposSala>>> GetTiposSalas()
        {
            return await _context.TiposSalas
                .Include(ts => ts.Salas)
                .ToListAsync();
        }

        // GET: api/TiposSalas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TiposSala>> GetTiposSala(int id)
        {
            var tiposSala = await _context.TiposSalas
                .Include(ts => ts.Salas)
                .FirstOrDefaultAsync(ts => ts.IdTipoSala == id);

            if (tiposSala == null)
            {
                return NotFound();
            }

            return tiposSala;
        }

        // PUT: api/TiposSalas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTiposSala(int id, TiposSala tiposSala)
        {
            if (id != tiposSala.IdTipoSala)
            {
                return BadRequest("The provided ID does not match the TiposSala ID.");
            }

            // Validate required fields
            if (string.IsNullOrWhiteSpace(tiposSala.Nombre))
            {
                return BadRequest("Nombre is required.");
            }

            // Check for duplicate Nombre (excluding current TiposSala)
            if (await _context.TiposSalas.AnyAsync(ts => ts.Nombre == tiposSala.Nombre && ts.IdTipoSala != id))
            {
                return Conflict("A TiposSala with this Nombre already exists.");
            }

            // Prevent overposting by explicitly setting properties
            var existingTiposSala = await _context.TiposSalas.FindAsync(id);
            if (existingTiposSala == null)
            {
                return NotFound();
            }

            existingTiposSala.Nombre = tiposSala.Nombre;

            _context.Entry(existingTiposSala).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TiposSalaExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // POST: api/TiposSalas
        [HttpPost]
        public async Task<ActionResult<TiposSala>> PostTiposSala(TiposSala tiposSala)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(tiposSala.Nombre))
            {
                return BadRequest("Nombre is required.");
            }

            // Check for duplicate Nombre
            if (await _context.TiposSalas.AnyAsync(ts => ts.Nombre == tiposSala.Nombre))
            {
                return Conflict("A TiposSala with this Nombre already exists.");
            }

            _context.TiposSalas.Add(tiposSala);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (TiposSalaExists(tiposSala.IdTipoSala))
                {
                    return Conflict();
                }
                throw;
            }

            return CreatedAtAction(nameof(GetTiposSala), new { id = tiposSala.IdTipoSala }, tiposSala);
        }

        // DELETE: api/TiposSalas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTiposSala(int id)
        {
            var tiposSala = await _context.TiposSalas.FindAsync(id);
            if (tiposSala == null)
            {
                return NotFound();
            }

            // Check for dependent records
            if (await _context.Salas.AnyAsync(s => s.IdTipoSala == id))
            {
                return BadRequest("Cannot delete TiposSala with associated Salas.");
            }

            _context.TiposSalas.Remove(tiposSala);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TiposSalaExists(int id)
        {
            return _context.TiposSalas.Any(e => e.IdTipoSala == id);
        }
    }
}
