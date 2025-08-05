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
    public class DirectoresController : ControllerBase
    {
        private readonly TuDbContext _context;

        public DirectoresController(TuDbContext context)
        {
            _context = context;
        }


        // GET: api/Directores
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Directore>>> GetDirectores()
        {
            return await _context.Directores.ToListAsync();
        }

        // GET: api/Directores/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Directore>> GetDirectore(int id)
        {
            var directore = await _context.Directores.FindAsync(id);

            if (directore == null)
            {
                return NotFound();
            }

            return directore;
        }

        // PUT: api/Directores/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDirectore(int id, Directore directore)
        {
            if (id != directore.IdDirector)
            {
                return BadRequest();
            }

            _context.Entry(directore).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DirectoreExists(id))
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

        // POST: api/Directores
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Directore>> PostDirectore(Directore directore)
        {
            _context.Directores.Add(directore);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetDirectore", new { id = directore.IdDirector }, directore);
        }

        // DELETE: api/Directores/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDirectore(int id)
        {
            var directore = await _context.Directores.FindAsync(id);
            if (directore == null)
            {
                return NotFound();
            }

            _context.Directores.Remove(directore);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool DirectoreExists(int id)
        {
            return _context.Directores.Any(e => e.IdDirector == id);
        }
    }
}
