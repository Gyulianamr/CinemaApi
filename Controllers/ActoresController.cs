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
    public class ActoresController : ControllerBase
    {
        private readonly TuDbContext _context;

        public ActoresController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/Actores
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetActores()
        {
            return await _context.Actores
                .Include(a => a.IdPersonaNavigation)
                .Select(a => new
                {
                    a.IdActor,
                    Persona = new
                    {
                        a.IdPersonaNavigation.Pnombre,
                        a.IdPersonaNavigation.Snombre,
                        a.IdPersonaNavigation.Papellido,
                        a.IdPersonaNavigation.Sapellido,
                        a.IdPersonaNavigation.Email,
                        a.IdPersonaNavigation.FechaNacimiento
                    },
                    PeliculasCount = a.PeliculasActores.Count
                })
                .ToListAsync();
        }

        // GET: api/Actores/5
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetActore(int id)
        {
            var actore = await _context.Actores
                .Include(a => a.IdPersonaNavigation)
                .Include(a => a.PeliculasActores)
                    .ThenInclude(pa => pa.IdPeliculaNavigation)
                .FirstOrDefaultAsync(a => a.IdActor == id);

            if (actore == null)
            {
                return NotFound(new { Message = $"No se encontró el actor con ID {id}" });
            }

            var result = new
            {
                actore.IdActor,
                Persona = new
                {
                    actore.IdPersonaNavigation.IdPersona,
                    actore.IdPersonaNavigation.Pnombre,
                    actore.IdPersonaNavigation.Snombre,
                    actore.IdPersonaNavigation.Papellido,
                    actore.IdPersonaNavigation.Sapellido,
                    actore.IdPersonaNavigation.Email,
                    actore.IdPersonaNavigation.FechaNacimiento
                },
                Peliculas = actore.PeliculasActores.Select(pa => new
                {
                    pa.IdPelicula,
                    pa.Rol,
                    PeliculaNombre = pa.IdPeliculaNavigation.Titulo // Asumiendo que Pelicula tiene un campo Titulo
                })
            };

            return Ok(result);
        }

        // PUT: api/Actores/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutActore(int id, Actore actore)
        {
            if (id != actore.IdActor)
            {
                return BadRequest(new { Message = "El ID en la URL no coincide con el ID del actor" });
            }

            // Verificar si la persona existe
            var personaExists = await _context.Personas.AnyAsync(p => p.IdPersona == actore.IdPersona);
            if (!personaExists)
            {
                return BadRequest(new { Message = "La persona especificada no existe" });
            }

            _context.Entry(actore).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ActoreExists(id))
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

        // POST: api/Actores
        [HttpPost]
        public async Task<ActionResult<Actore>> PostActore([FromBody] ActorCreateDto actorDto)
        {
            // Validar que la persona existe
            var persona = await _context.Personas.FindAsync(actorDto.IdPersona);
            if (persona == null)
            {
                return BadRequest(new { Message = "La persona especificada no existe" });
            }

            var actore = new Actore
            {
                IdPersona = actorDto.IdPersona
            };

            _context.Actores.Add(actore);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetActore", new { id = actore.IdActor }, actore);
        }

        // DELETE: api/Actores/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteActore(int id)
        {
            var actore = await _context.Actores
                .Include(a => a.PeliculasActores)
                .FirstOrDefaultAsync(a => a.IdActor == id);

            if (actore == null)
            {
                return NotFound(new { Message = $"No se encontró el actor con ID {id}" });
            }

            // Verificar si tiene películas asociadas
            if (actore.PeliculasActores.Any())
            {
                return BadRequest(new { Message = "No se puede eliminar el actor porque tiene películas asociadas" });
            }

            _context.Actores.Remove(actore);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ActoreExists(int id)
        {
            return _context.Actores.Any(e => e.IdActor == id);
        }
    }


    public class ActorCreateDto
    {
        public int IdPersona { get; set; }
    }
}