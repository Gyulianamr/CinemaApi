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
    public class TiposButacasController : ControllerBase
    {
        private readonly TuDbContext _context;

        public TiposButacasController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/TiposButacas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TiposButaca>>> GetTiposButacas()
        {
            return await _context.TiposButacas
                .Include(tb => tb.Butacas)
                .ToListAsync();
        }

        // GET: api/TiposButacas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TiposButaca>> GetTiposButaca(int id)
        {
            var tiposButaca = await _context.TiposButacas
                .Include(tb => tb.Butacas)
                .FirstOrDefaultAsync(tb => tb.IdTipoButaca == id);

            if (tiposButaca == null)
            {
                return NotFound();
            }

            return tiposButaca;
        }

        // PUT: api/TiposButacas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTiposButaca(int id, TiposButaca tiposButaca)
        {
            if (id != tiposButaca.IdTipoButaca)
            {
                return BadRequest("The provided ID does not match the TiposButaca ID.");
            }

            // Validate required fields
            if (string.IsNullOrWhiteSpace(tiposButaca.Nombre))
            {
                return BadRequest("Nombre is required.");
            }

            // Validate business logic
            if (tiposButaca.PrecioAdicional < 0)
            {
                return BadRequest("PrecioAdicional cannot be negative.");
            }

            // Check for duplicate Nombre (excluding current TiposButaca)
            if (await _context.TiposButacas.AnyAsync(tb => tb.Nombre == tiposButaca.Nombre && tb.IdTipoButaca != id))
            {
                return Conflict("A TiposButaca with this Nombre already exists.");
            }

            // Prevent overposting by explicitly setting properties
            var existingTiposButaca = await _context.TiposButacas.FindAsync(id);
            if (existingTiposButaca == null)
            {
                return NotFound();
            }

            existingTiposButaca.Nombre = tiposButaca.Nombre;
            existingTiposButaca.PrecioAdicional = tiposButaca.PrecioAdicional;

            _context.Entry(existingTiposButaca).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TiposButacaExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // POST: api/TiposButacas
        [HttpPost]
        public async Task<ActionResult<TiposButaca>> PostTiposButaca(TiposButaca tiposButaca)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(tiposButaca.Nombre))
            {
                return BadRequest("Nombre is required.");
            }

            // Validate business logic
            if (tiposButaca.PrecioAdicional < 0)
            {
                return BadRequest("PrecioAdicional cannot be negative.");
            }

            // Check for duplicate Nombre
            if (await _context.TiposButacas.AnyAsync(tb => tb.Nombre == tiposButaca.Nombre))
            {
                return Conflict("A TiposButaca with this Nombre already exists.");
            }

            _context.TiposButacas.Add(tiposButaca);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (TiposButacaExists(tiposButaca.IdTipoButaca))
                {
                    return Conflict();
                }
                throw;
            }

            return CreatedAtAction(nameof(GetTiposButaca), new { id = tiposButaca.IdTipoButaca }, tiposButaca);
        }

        // DELETE: api/TiposButacas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTiposButaca(int id)
        {
            var tiposButaca = await _context.TiposButacas.FindAsync(id);
            if (tiposButaca == null)
            {
                return NotFound();
            }

            // Check for dependent records
            if (await _context.Butacas.AnyAsync(b => b.IdTipoButaca == id))
            {
                return BadRequest("Cannot delete TiposButaca with associated Butacas.");
            }

            _context.TiposButacas.Remove(tiposButaca);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TiposButacaExists(int id)
        {
            return _context.TiposButacas.Any(e => e.IdTipoButaca == id);
        }
    }
}
