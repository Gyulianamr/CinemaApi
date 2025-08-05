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
    public class FormatosPeliculasController : ControllerBase
    {
        private readonly TuDbContext _context;

        public FormatosPeliculasController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/FormatosPeliculas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FormatosPelicula>>> GetFormatosPeliculas()
        {
            return await _context.FormatosPeliculas.ToListAsync();
        }

        // GET: api/FormatosPeliculas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FormatosPelicula>> GetFormatosPelicula(int id)
        {
            var formatosPelicula = await _context.FormatosPeliculas.FindAsync(id);

            if (formatosPelicula == null)
            {
                return NotFound();
            }

            return formatosPelicula;
        }

        // PUT: api/FormatosPeliculas/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFormatosPelicula(int id, FormatosPelicula formatosPelicula)
        {
            if (id != formatosPelicula.IdFormato)
            {
                return BadRequest();
            }

            _context.Entry(formatosPelicula).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FormatosPeliculaExists(id))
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

        // POST: api/FormatosPeliculas
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<FormatosPelicula>> PostFormatosPelicula(FormatosPelicula formatosPelicula)
        {
            _context.FormatosPeliculas.Add(formatosPelicula);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetFormatosPelicula", new { id = formatosPelicula.IdFormato }, formatosPelicula);
        }

        // DELETE: api/FormatosPeliculas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFormatosPelicula(int id)
        {
            var formatosPelicula = await _context.FormatosPeliculas.FindAsync(id);
            if (formatosPelicula == null)
            {
                return NotFound();
            }

            _context.FormatosPeliculas.Remove(formatosPelicula);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool FormatosPeliculaExists(int id)
        {
            return _context.FormatosPeliculas.Any(e => e.IdFormato == id);
        }
    }
}
