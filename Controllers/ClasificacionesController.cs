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
    public class ClasificacionesController : ControllerBase
    {
        private readonly TuDbContext _context;

        public ClasificacionesController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/Clasificaciones
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClasificacionesPelicula>>> GetClasificacionesPeliculas()
        {
            return await _context.ClasificacionesPeliculas.ToListAsync();
        }

        // GET: api/Clasificaciones/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ClasificacionesPelicula>> GetClasificacionesPelicula(int id)
        {
            var clasificacionesPelicula = await _context.ClasificacionesPeliculas.FindAsync(id);

            if (clasificacionesPelicula == null)
            {
                return NotFound();
            }

            return clasificacionesPelicula;
        }

        // PUT: api/Clasificaciones/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutClasificacionesPelicula(int id, ClasificacionesPelicula clasificacionesPelicula)
        {
            if (id != clasificacionesPelicula.IdClasificacion)
            {
                return BadRequest();
            }

            _context.Entry(clasificacionesPelicula).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClasificacionesPeliculaExists(id))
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

        // POST: api/Clasificaciones
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ClasificacionesPelicula>> PostClasificacionesPelicula(ClasificacionesPelicula clasificacionesPelicula)
        {
            _context.ClasificacionesPeliculas.Add(clasificacionesPelicula);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetClasificacionesPelicula", new { id = clasificacionesPelicula.IdClasificacion }, clasificacionesPelicula);
        }

        // DELETE: api/Clasificaciones/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClasificacionesPelicula(int id)
        {
            var clasificacionesPelicula = await _context.ClasificacionesPeliculas.FindAsync(id);
            if (clasificacionesPelicula == null)
            {
                return NotFound();
            }

            _context.ClasificacionesPeliculas.Remove(clasificacionesPelicula);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        private bool ClasificacionesPeliculaExists(int id)
        {
            return _context.ClasificacionesPeliculas.Any(e => e.IdClasificacion == id);
        }
    }
}
