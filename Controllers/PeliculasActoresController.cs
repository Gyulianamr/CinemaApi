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
    public class PeliculasActoresController : ControllerBase
    {
        private readonly TuDbContext _context;

        public PeliculasActoresController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/PeliculasActores
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PeliculasActore>>> GetPeliculasActores()
        {
            return await _context.PeliculasActores
                .Include(pa => pa.IdPeliculaNavigation)
                .Include(pa => pa.IdActorNavigation)
                .ThenInclude(a => a.IdPersonaNavigation)
                .ToListAsync();
        }

        // GET: api/PeliculasActores/pelicula/{idPelicula}/actor/{idActor}
        [HttpGet("pelicula/{idPelicula}/actor/{idActor}")]
        public async Task<ActionResult<PeliculasActore>> GetPeliculasActore(int idPelicula, int idActor)
        {
            var peliculasActore = await _context.PeliculasActores
                .Include(pa => pa.IdPeliculaNavigation)
                .Include(pa => pa.IdActorNavigation)
                .ThenInclude(a => a.IdPersonaNavigation)
                .FirstOrDefaultAsync(pa => pa.IdPelicula == idPelicula && pa.IdActor == idActor);

            if (peliculasActore == null)
            {
                return NotFound();
            }

            return peliculasActore;
        }

        // PUT: api/PeliculasActores/pelicula/{idPelicula}/actor/{idActor}
        [HttpPut("pelicula/{idPelicula}/actor/{idActor}")]
        public async Task<IActionResult> PutPeliculasActore(int idPelicula, int idActor, PeliculasActore peliculasActore)
        {
            if (idPelicula != peliculasActore.IdPelicula || idActor != peliculasActore.IdActor)
            {
                return BadRequest("The provided IDs do not match the PeliculasActore IDs.");
            }

            // Validate related entities
            if (!await _context.Peliculas.AnyAsync(p => p.IdPelicula == peliculasActore.IdPelicula))
            {
                return BadRequest("Invalid Pelicula ID.");
            }

            if (!await _context.Actores.AnyAsync(a => a.IdActor == peliculasActore.IdActor))
            {
                return BadRequest("Invalid Actor ID.");
            }

            // Validate business logic
            if (string.IsNullOrWhiteSpace(peliculasActore.Rol))
            {
                return BadRequest("Rol cannot be empty.");
            }

            // Prevent overposting by explicitly setting properties
            var existingPeliculasActore = await _context.PeliculasActores
                .FirstOrDefaultAsync(pa => pa.IdPelicula == idPelicula && pa.IdActor == idActor);
            if (existingPeliculasActore == null)
            {
                return NotFound();
            }

            existingPeliculasActore.Rol = peliculasActore.Rol;

            _context.Entry(existingPeliculasActore).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PeliculasActoreExists(idPelicula, idActor))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // POST: api/PeliculasActores
        [HttpPost]
        public async Task<ActionResult<PeliculasActore>> PostPeliculasActore(PeliculasActore peliculasActore)
        {
            // Validate related entities
            if (!await _context.Peliculas.AnyAsync(p => p.IdPelicula == peliculasActore.IdPelicula))
            {
                return BadRequest("Invalid Pelicula ID.");
            }

            if (!await _context.Actores.AnyAsync(a => a.IdActor == peliculasActore.IdActor))
            {
                return BadRequest("Invalid Actor ID.");
            }

            // Validate business logic
            if (string.IsNullOrWhiteSpace(peliculasActore.Rol))
            {
                return BadRequest("Rol cannot be empty.");
            }

            // Check for duplicate entry
            if (await _context.PeliculasActores.AnyAsync(pa => pa.IdPelicula == peliculasActore.IdPelicula && pa.IdActor == peliculasActore.IdActor))
            {
                return Conflict("This Pelicula-Actor relationship already exists.");
            }

            _context.PeliculasActores.Add(peliculasActore);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (PeliculasActoreExists(peliculasActore.IdPelicula, peliculasActore.IdActor))
                {
                    return Conflict();
                }
                throw;
            }

            return CreatedAtAction(nameof(GetPeliculasActore), new { idPelicula = peliculasActore.IdPelicula, idActor = peliculasActore.IdActor }, peliculasActore);
        }

        // DELETE: api/PeliculasActores/pelicula/{idPelicula}/actor/{idActor}
        [HttpDelete("pelicula/{idPelicula}/actor/{idActor}")]
        public async Task<IActionResult> DeletePeliculasActore(int idPelicula, int idActor)
        {
            var peliculasActore = await _context.PeliculasActores
                .FirstOrDefaultAsync(pa => pa.IdPelicula == idPelicula && pa.IdActor == idActor);
            if (peliculasActore == null)
            {
                return NotFound();
            }

            _context.PeliculasActores.Remove(peliculasActore);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PeliculasActoreExists(int idPelicula, int idActor)
        {
            return _context.PeliculasActores.Any(e => e.IdPelicula == idPelicula && e.IdActor == idActor);
        }
    }
}