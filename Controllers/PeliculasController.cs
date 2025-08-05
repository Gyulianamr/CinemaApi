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
    public class PeliculasController : ControllerBase
    {
        private readonly TuDbContext _context;

        public PeliculasController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/Peliculas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pelicula>>> GetPeliculas()
        {
            return await _context.Peliculas
                .AsNoTracking()
                .Select(p => new Pelicula
                {
                    IdPelicula = p.IdPelicula,
                    Titulo = p.Titulo,
                    IdGenero = p.IdGenero,
                    IdClasificacion = p.IdClasificacion,
                    IdDirector = p.IdDirector,
                    Duracion = p.Duracion,
                    FechaEstreno = p.FechaEstreno,
                    Sinopsis = p.Sinopsis,
                    Poster=p.Poster,
                    // Relaciones básicas sin recursividad
                    IdGeneroNavigation = new GenerosPelicula
                    {
                        IdGenero = p.IdGeneroNavigation.IdGenero,
                        Nombre = p.IdGeneroNavigation.Nombre
                    },
                    IdClasificacionNavigation = new ClasificacionesPelicula
                    {
                        IdClasificacion = p.IdClasificacionNavigation.IdClasificacion,
                        Nombre = p.IdClasificacionNavigation.Nombre
                    },
                    IdDirectorNavigation = new Directore
                    {
                        IdDirector = p.IdDirectorNavigation.IdDirector,
                        IdPersonaNavigation = new Persona
                        {
                            Pnombre = p.IdDirectorNavigation.IdPersonaNavigation.Pnombre,
                            Papellido = p.IdDirectorNavigation.IdPersonaNavigation.Papellido
                        }
                    }
                })
                .ToListAsync();
        }

        // GET: api/Peliculas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Pelicula>> GetPelicula(int id)
        {
            var pelicula = await _context.Peliculas
                .AsNoTracking()
                .Include(p => p.IdIdiomas)
                .Include(p => p.PeliculasActores)
                    .ThenInclude(pa => pa.IdActorNavigation)
                    .ThenInclude(a => a.IdPersonaNavigation)
                .Where(p => p.IdPelicula == id)
                .Select(p => new Pelicula
                {
                    IdPelicula = p.IdPelicula,
                    Titulo = p.Titulo,
                    IdGenero = p.IdGenero,
                    IdClasificacion = p.IdClasificacion,
                    IdDirector = p.IdDirector,
                    Duracion = p.Duracion,
                    FechaEstreno = p.FechaEstreno,
                    Sinopsis = p.Sinopsis,
                    // Relaciones básicas
                    IdGeneroNavigation = new GenerosPelicula
                    {
                        IdGenero = p.IdGeneroNavigation.IdGenero,
                        Nombre = p.IdGeneroNavigation.Nombre
                    },
                    IdClasificacionNavigation = new ClasificacionesPelicula
                    {
                        IdClasificacion = p.IdClasificacionNavigation.IdClasificacion,
                        Nombre = p.IdClasificacionNavigation.Nombre
                    },
                    IdDirectorNavigation = new Directore
                    {
                        IdDirector = p.IdDirectorNavigation.IdDirector,
                        IdPersonaNavigation = new Persona
                        {
                            IdPersona = p.IdDirectorNavigation.IdPersonaNavigation.IdPersona,
                            Pnombre = p.IdDirectorNavigation.IdPersonaNavigation.Pnombre,
                            Snombre = p.IdDirectorNavigation.IdPersonaNavigation.Snombre,
                            Papellido = p.IdDirectorNavigation.IdPersonaNavigation.Papellido,
                            Sapellido = p.IdDirectorNavigation.IdPersonaNavigation.Sapellido
                        }
                    },
                    // Idiomas
                    IdIdiomas = p.IdIdiomas.Select(i => new Idioma
                    {
                        IdIdioma = i.IdIdioma,
                        Nombre = i.Nombre,
                        CodigoIso = i.CodigoIso
                    }).ToList(),
                    // Actores con sus personas
                    PeliculasActores = p.PeliculasActores.Select(pa => new PeliculasActore
                    {
                        IdActor = pa.IdActor,
                        Rol = pa.Rol,
                        IdActorNavigation = new Actore
                        {
                            IdActor = pa.IdActorNavigation.IdActor,
                            IdPersonaNavigation = new Persona
                            {
                                IdPersona = pa.IdActorNavigation.IdPersonaNavigation.IdPersona,
                                Pnombre = pa.IdActorNavigation.IdPersonaNavigation.Pnombre,
                                Snombre = pa.IdActorNavigation.IdPersonaNavigation.Snombre,
                                Papellido = pa.IdActorNavigation.IdPersonaNavigation.Papellido,
                                Sapellido = pa.IdActorNavigation.IdPersonaNavigation.Sapellido
                            }
                        }
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (pelicula == null)
            {
                return NotFound();
            }

            return pelicula;
        }

        // POST: api/Peliculas
        [HttpPost]
        public async Task<ActionResult<Pelicula>> PostPelicula(Pelicula pelicula)
        {
            // Validar relaciones
            if (!_context.GenerosPeliculas.Any(g => g.IdGenero == pelicula.IdGenero))
                return BadRequest("Género no válido");

            if (!_context.ClasificacionesPeliculas.Any(c => c.IdClasificacion == pelicula.IdClasificacion))
                return BadRequest("Clasificación no válida");

            if (!_context.Directores.Any(d => d.IdDirector == pelicula.IdDirector))
                return BadRequest("Director no válido");

            // Limpiar relaciones que no deben incluirse en la creación
            pelicula.IdGeneroNavigation = null;
            pelicula.IdClasificacionNavigation = null;
            pelicula.IdDirectorNavigation = null;
            pelicula.IdIdiomas = null;
            pelicula.PeliculasActores = null;

            _context.Peliculas.Add(pelicula);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPelicula", new { id = pelicula.IdPelicula }, pelicula);
        }

        // PUT: api/Peliculas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPelicula(int id, Pelicula pelicula)
        {
            if (id != pelicula.IdPelicula)
            {
                return BadRequest();
            }

            // Validar relaciones
            if (!_context.GenerosPeliculas.Any(g => g.IdGenero == pelicula.IdGenero))
                return BadRequest("Género no válido");

            if (!_context.ClasificacionesPeliculas.Any(c => c.IdClasificacion == pelicula.IdClasificacion))
                return BadRequest("Clasificación no válida");

            if (!_context.Directores.Any(d => d.IdDirector == pelicula.IdDirector))
                return BadRequest("Director no válido");

            // Obtener película existente
            var existingPelicula = await _context.Peliculas.FindAsync(id);
            if (existingPelicula == null)
            {
                return NotFound();
            }

            // Actualizar solo campos permitidos
            existingPelicula.Titulo = pelicula.Titulo;
            existingPelicula.IdGenero = pelicula.IdGenero;
            existingPelicula.IdClasificacion = pelicula.IdClasificacion;
            existingPelicula.IdDirector = pelicula.IdDirector;
            existingPelicula.Duracion = pelicula.Duracion;
            existingPelicula.FechaEstreno = pelicula.FechaEstreno;
            existingPelicula.Sinopsis = pelicula.Sinopsis;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PeliculaExists(id))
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

        // DELETE: api/Peliculas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePelicula(int id)
        {
            var pelicula = await _context.Peliculas.FindAsync(id);
            if (pelicula == null)
            {
                return NotFound();
            }

            _context.Peliculas.Remove(pelicula);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // POST: api/Peliculas/5/Idiomas
        [HttpPost("{id}/Idiomas")]
        public async Task<IActionResult> AddIdiomaToPelicula(int id, [FromBody] int idIdioma)
        {
            var pelicula = await _context.Peliculas
                .Include(p => p.IdIdiomas)
                .FirstOrDefaultAsync(p => p.IdPelicula == id);

            if (pelicula == null)
                return NotFound("Película no encontrada");

            var idioma = await _context.Idiomas.FindAsync(idIdioma);
            if (idioma == null)
                return NotFound("Idioma no encontrado");

            // Evitar duplicados
            if (!pelicula.IdIdiomas.Any(i => i.IdIdioma == idIdioma))
            {
                pelicula.IdIdiomas.Add(idioma);
                await _context.SaveChangesAsync();
            }

            return NoContent();
        }

        // DELETE: api/Peliculas/5/Idiomas/2
        [HttpDelete("{id}/Idiomas/{idIdioma}")]
        public async Task<IActionResult> RemoveIdiomaFromPelicula(int id, int idIdioma)
        {
            var pelicula = await _context.Peliculas
                .Include(p => p.IdIdiomas)
                .FirstOrDefaultAsync(p => p.IdPelicula == id);

            if (pelicula == null)
                return NotFound("Película no encontrada");

            var idioma = pelicula.IdIdiomas.FirstOrDefault(i => i.IdIdioma == idIdioma);
            if (idioma == null)
                return NotFound("Idioma no asociado a la película");

            pelicula.IdIdiomas.Remove(idioma);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // POST: api/Peliculas/5/Actores
        [HttpPost("{id}/Actores")]
        public async Task<IActionResult> AddActorToPelicula(int id, [FromBody] ActorPeliculaRequest request)
        {
            var pelicula = await _context.Peliculas.FindAsync(id);
            if (pelicula == null)
                return NotFound("Película no encontrada");

            var actor = await _context.Actores.FindAsync(request.IdActor);
            if (actor == null)
                return NotFound("Actor no encontrado");

            // Evitar duplicados
            if (!_context.PeliculasActores.Any(pa => pa.IdPelicula == id && pa.IdActor == request.IdActor))
            {
                var peliculaActor = new PeliculasActore
                {
                    IdPelicula = id,
                    IdActor = request.IdActor,
                    Rol = request.Rol
                };

                _context.PeliculasActores.Add(peliculaActor);
                await _context.SaveChangesAsync();
            }

            return NoContent();
        }

        // PUT: api/Peliculas/5/Actores/2
        [HttpPut("{id}/Actores/{idActor}")]
        public async Task<IActionResult> UpdateActorRol(int id, int idActor, [FromBody] string rol)
        {
            var peliculaActor = await _context.PeliculasActores
                .FirstOrDefaultAsync(pa => pa.IdPelicula == id && pa.IdActor == idActor);

            if (peliculaActor == null)
                return NotFound("Relación película-actor no encontrada");

            peliculaActor.Rol = rol;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Peliculas/5/Actores/2
        [HttpDelete("{id}/Actores/{idActor}")]
        public async Task<IActionResult> RemoveActorFromPelicula(int id, int idActor)
        {
            var peliculaActor = await _context.PeliculasActores
                .FirstOrDefaultAsync(pa => pa.IdPelicula == id && pa.IdActor == idActor);

            if (peliculaActor == null)
                return NotFound("Relación película-actor no encontrada");

            _context.PeliculasActores.Remove(peliculaActor);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PeliculaExists(int id)
        {
            return _context.Peliculas.Any(e => e.IdPelicula == id);
        }
    }

    // Clase auxiliar para agregar actores
    public class ActorPeliculaRequest
    {
        public int IdActor { get; set; }
        public string Rol { get; set; }
    }
}