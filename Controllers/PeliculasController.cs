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
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        // GET: api/Peliculas
        [HttpGet]
        public async Task<IActionResult> GetPeliculas()
        {
            try
            {
                var peliculas = await _context.Peliculas
                    .AsNoTracking()
                    .Include(p => p.IdIdiomas) // Include languages
                    .Select(p => new PeliculaListDto
                    {
                        IdPelicula = p.IdPelicula,
                        Titulo = p.Titulo,
                        IdGenero = p.IdGenero,
                        IdClasificacion = p.IdClasificacion,
                        IdDirector = p.IdDirector,
                        Duracion = p.Duracion,
                        FechaEstreno = p.FechaEstreno,
                        Sinopsis = p.Sinopsis,
                        Idiomas = p.IdIdiomas.Select(i => new IdiomaDto
                        {
                            IdIdioma = i.IdIdioma,
                            Nombre = i.Nombre,
                            CodigoIso = i.CodigoIso
                        }).ToList()
                    })
                    .ToListAsync();

                return Ok(peliculas);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error al obtener las películas: {ex.Message}");
            }
        }

        // GET: api/Peliculas/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPelicula(int id)
        {
            try
            {
                var pelicula = await _context.Peliculas
                    .AsNoTracking()
                    .Include(p => p.IdIdiomas)
                    .Include(p => p.PeliculasActores)
                        .ThenInclude(pa => pa.IdActorNavigation)
                        .ThenInclude(a => a.IdPersonaNavigation)
                    .Where(p => p.IdPelicula == id)
                    .Select(p => new PeliculaDetailDto
                    {
                        IdPelicula = p.IdPelicula,
                        Titulo = p.Titulo,
                        IdGenero = p.IdGenero,
                        IdClasificacion = p.IdClasificacion,
                        IdDirector = p.IdDirector,
                        Duracion = p.Duracion,
                        FechaEstreno = p.FechaEstreno,
                        Sinopsis = p.Sinopsis,
                        Idiomas = p.IdIdiomas.Select(i => new IdiomaDto
                        {
                            IdIdioma = i.IdIdioma,
                            Nombre = i.Nombre,
                            CodigoIso = i.CodigoIso
                        }).ToList(),
                        Actores = p.PeliculasActores.Select(pa => new PeliculaActorDto
                        {
                            IdActor = pa.IdActor,
                            Rol = pa.Rol,
                            NombreCompleto = $"{pa.IdActorNavigation.IdPersonaNavigation.Pnombre} {pa.IdActorNavigation.IdPersonaNavigation.Snombre} {pa.IdActorNavigation.IdPersonaNavigation.Papellido} {pa.IdActorNavigation.IdPersonaNavigation.Sapellido}".Trim()
                        }).ToList()
                    })
                    .FirstOrDefaultAsync();

                if (pelicula == null)
                {
                    return NotFound("Película no encontrada");
                }

                return Ok(pelicula);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error al obtener la película: {ex.Message}");
            }
        }

        // POST: api/Peliculas
        [HttpPost]
        public async Task<IActionResult> PostPelicula(PeliculaCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Validar relaciones
                if (!await _context.GenerosPeliculas.AnyAsync(g => g.IdGenero == dto.IdGenero))
                    return BadRequest("Género no válido");

                if (!await _context.ClasificacionesPeliculas.AnyAsync(c => c.IdClasificacion == dto.IdClasificacion))
                    return BadRequest("Clasificación no válida");

                if (!await _context.Directores.AnyAsync(d => d.IdDirector == dto.IdDirector))
                    return BadRequest("Director no válido");

                // Validar idiomas si se proporcionan
                if (dto.IdIdiomas != null && dto.IdIdiomas.Any())
                {
                    var invalidIdiomas = dto.IdIdiomas.Except(await _context.Idiomas.Select(i => i.IdIdioma).ToListAsync()).ToList();
                    if (invalidIdiomas.Any())
                        return BadRequest($"Los siguientes IDs de idiomas no son válidos: {string.Join(", ", invalidIdiomas)}");
                }

                var pelicula = new Pelicula
                {
                    Titulo = dto.Titulo,
                    IdGenero = dto.IdGenero,
                    IdClasificacion = dto.IdClasificacion,
                    IdDirector = dto.IdDirector,
                    Duracion = dto.Duracion,
                    FechaEstreno = dto.FechaEstreno,
                    Sinopsis = dto.Sinopsis
                };

                _context.Peliculas.Add(pelicula);
                await _context.SaveChangesAsync();

                // Agregar idiomas si se proporcionaron
                if (dto.IdIdiomas != null && dto.IdIdiomas.Any())
                {
                    foreach (var idIdioma in dto.IdIdiomas.Distinct())
                    {
                        var idioma = await _context.Idiomas.FindAsync(idIdioma);
                        if (idioma != null)
                        {
                            pelicula.IdIdiomas.Add(idioma);
                        }
                    }
                    await _context.SaveChangesAsync();
                }

                return CreatedAtAction(
                    nameof(GetPelicula),
                    new { id = pelicula.IdPelicula },
                    new PeliculaListDto
                    {
                        IdPelicula = pelicula.IdPelicula,
                        Titulo = pelicula.Titulo,
                        IdGenero = pelicula.IdGenero,
                        IdClasificacion = pelicula.IdClasificacion,
                        IdDirector = pelicula.IdDirector,
                        Duracion = pelicula.Duracion,
                        FechaEstreno = pelicula.FechaEstreno,
                        Sinopsis = pelicula.Sinopsis,
                        Idiomas = pelicula.IdIdiomas.Select(i => new IdiomaDto
                        {
                            IdIdioma = i.IdIdioma,
                            Nombre = i.Nombre,
                            CodigoIso = i.CodigoIso
                        }).ToList()
                    });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error al crear la película: {ex.Message}");
            }
        }

        // PUT: api/Peliculas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPelicula(int id, PeliculaUpdateDto dto)
        {
            if (id != dto.IdPelicula)
            {
                return BadRequest("ID de película no válido");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Additional validations
            if (string.IsNullOrWhiteSpace(dto.Titulo))
            {
                return BadRequest("El título de la película es requerido");
            }

            if (dto.Duracion <= 0)
            {
                return BadRequest("La duración debe ser mayor que 0 minutos");
            }

            if (dto.FechaEstreno.HasValue && dto.FechaEstreno > DateOnly.FromDateTime(DateTime.Today))
            {
                return BadRequest("La fecha de estreno no puede estar en el futuro");
            }

            try
            {
                // Validar relaciones
                if (!await _context.GenerosPeliculas.AnyAsync(g => g.IdGenero == dto.IdGenero))
                    return BadRequest("Género no válido");

                if (!await _context.ClasificacionesPeliculas.AnyAsync(c => c.IdClasificacion == dto.IdClasificacion))
                    return BadRequest("Clasificación no válida");

                if (!await _context.Directores.AnyAsync(d => d.IdDirector == dto.IdDirector))
                    return BadRequest("Director no válido");

                // Validar idiomas si se proporcionan
                if (dto.IdIdiomas != null && dto.IdIdiomas.Any())
                {
                    var invalidIdiomas = dto.IdIdiomas.Except(await _context.Idiomas.Select(i => i.IdIdioma).ToListAsync()).ToList();
                    if (invalidIdiomas.Any())
                        return BadRequest($"Los siguientes IDs de idiomas no son válidos: {string.Join(", ", invalidIdiomas)}");
                }

                var existingPelicula = await _context.Peliculas
                    .Include(p => p.IdIdiomas)
                    .FirstOrDefaultAsync(p => p.IdPelicula == id);

                if (existingPelicula == null)
                {
                    return NotFound("Película no encontrada");
                }

                // Actualizar campos
                existingPelicula.Titulo = dto.Titulo;
                existingPelicula.IdGenero = dto.IdGenero;
                existingPelicula.IdClasificacion = dto.IdClasificacion;
                existingPelicula.IdDirector = dto.IdDirector;
                existingPelicula.Duracion = dto.Duracion;
                existingPelicula.FechaEstreno = dto.FechaEstreno;
                existingPelicula.Sinopsis = dto.Sinopsis;

                // Sincronizar idiomas si se proporcionan
                if (dto.IdIdiomas != null)
                {
                    var currentIds = existingPelicula.IdIdiomas.Select(i => i.IdIdioma).ToList();

                    // IDs a remover
                    var toRemove = currentIds.Except(dto.IdIdiomas).ToList();
                    foreach (var rem in toRemove)
                    {
                        var idioma = existingPelicula.IdIdiomas.First(i => i.IdIdioma == rem);
                        existingPelicula.IdIdiomas.Remove(idioma);
                    }

                    // IDs a agregar
                    var toAdd = dto.IdIdiomas.Except(currentIds).ToList();
                    foreach (var add in toAdd)
                    {
                        var idioma = await _context.Idiomas.FindAsync(add);
                        if (idioma != null)
                        {
                            existingPelicula.IdIdiomas.Add(idioma);
                        }
                    }
                }

                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await PeliculaExistsAsync(id))
                {
                    return NotFound("Película no encontrada");
                }
                throw;
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error al actualizar la película: {ex.Message}");
            }
        }

        // DELETE: api/Peliculas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePelicula(int id)
        {
            try
            {
                var pelicula = await _context.Peliculas.FindAsync(id);
                if (pelicula == null)
                {
                    return NotFound("Película no encontrada");
                }

                _context.Peliculas.Remove(pelicula);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error al eliminar la película: {ex.Message}");
            }
        }

        // POST: api/Peliculas/5/Idiomas
        [HttpPost("{id}/Idiomas")]
        public async Task<IActionResult> AddIdiomaToPelicula(int id, [FromBody] int idIdioma)
        {
            try
            {
                var pelicula = await _context.Peliculas
                    .Include(p => p.IdIdiomas)
                    .FirstOrDefaultAsync(p => p.IdPelicula == id);

                if (pelicula == null)
                    return NotFound("Película no encontrada");

                var idioma = await _context.Idiomas.FindAsync(idIdioma);
                if (idioma == null)
                    return NotFound("Idioma no encontrado");

                if (pelicula.IdIdiomas.Any(i => i.IdIdioma == idIdioma))
                    return BadRequest("El idioma ya está asociado a la película");

                pelicula.IdIdiomas.Add(idioma);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error al agregar idioma: {ex.Message}");
            }
        }

        // DELETE: api/Peliculas/5/Idiomas/2
        [HttpDelete("{id}/Idiomas/{idIdioma}")]
        public async Task<IActionResult> RemoveIdiomaFromPelicula(int id, int idIdioma)
        {
            try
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
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error al eliminar idioma: {ex.Message}");
            }
        }

        // POST: api/Peliculas/5/Actores
        [HttpPost("{id}/Actores")]
        public async Task<IActionResult> AddActorToPelicula(int id, [FromBody] ActorPeliculaRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Rol))
            {
                return BadRequest("Los datos del actor son requeridos");
            }

            try
            {
                var pelicula = await _context.Peliculas.FindAsync(id);
                if (pelicula == null)
                    return NotFound("Película no encontrada");

                var actor = await _context.Actores.FindAsync(request.IdActor);
                if (actor == null)
                    return NotFound("Actor no encontrado");

                if (await _context.PeliculasActores.AnyAsync(pa => pa.IdPelicula == id && pa.IdActor == request.IdActor))
                    return BadRequest("El actor ya está asociado a la película");

                var peliculaActor = new PeliculasActore
                {
                    IdPelicula = id,
                    IdActor = request.IdActor,
                    Rol = request.Rol
                };

                _context.PeliculasActores.Add(peliculaActor);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error al agregar actor: {ex.Message}");
            }
        }

        // PUT: api/Peliculas/5/Actores/2
        [HttpPut("{id}/Actores/{idActor}")]
        public async Task<IActionResult> UpdateActorRol(int id, int idActor, [FromBody] string rol)
        {
            if (string.IsNullOrWhiteSpace(rol))
            {
                return BadRequest("El rol es requerido");
            }

            try
            {
                var peliculaActor = await _context.PeliculasActores
                    .FirstOrDefaultAsync(pa => pa.IdPelicula == id && pa.IdActor == idActor);

                if (peliculaActor == null)
                    return NotFound("Relación película-actor no encontrada");

                peliculaActor.Rol = rol;
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error al actualizar el rol: {ex.Message}");
            }
        }

        // DELETE: api/Peliculas/5/Actores/2
        [HttpDelete("{id}/Actores/{idActor}")]
        public async Task<IActionResult> RemoveActorFromPelicula(int id, int idActor)
        {
            try
            {
                var peliculaActor = await _context.PeliculasActores
                    .FirstOrDefaultAsync(pa => pa.IdPelicula == id && pa.IdActor == idActor);

                if (peliculaActor == null)
                    return NotFound("Relación película-actor no encontrada");

                _context.PeliculasActores.Remove(peliculaActor);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error al eliminar actor: {ex.Message}");
            }
        }

        private async Task<bool> PeliculaExistsAsync(int id)
        {
            return await _context.Peliculas.AnyAsync(e => e.IdPelicula == id);
        }
    }

    // DTOs para Peliculas
    public class PeliculaListDto
    {
        /// <example>1</example>
        public int IdPelicula { get; set; }

        /// <example>The Great Movie</example>
        public string Titulo { get; set; } = null!;

        /// <example>1</example>
        public int IdGenero { get; set; }

        /// <example>1</example>
        public int IdClasificacion { get; set; }

        /// <example>1</example>
        public int IdDirector { get; set; }

        /// <example>120</example>
        public int Duracion { get; set; }

        /// <example>2025-08-10</example>
        public DateOnly? FechaEstreno { get; set; }

        /// <example>An epic adventure.</example>
        public string? Sinopsis { get; set; }

        /// <example>[{ "IdIdioma": 1, "Nombre": "Español", "CodigoIso": "es" }, { "IdIdioma": 2, "Nombre": "Inglés", "CodigoIso": "en" }]</example>
        public List<IdiomaDto> Idiomas { get; set; } = new List<IdiomaDto>();
    }

    public class PeliculaDetailDto
    {
        /// <example>1</example>
        public int IdPelicula { get; set; }

        /// <example>The Great Movie</example>
        public string Titulo { get; set; } = null!;

        /// <example>1</example>
        public int IdGenero { get; set; }

        /// <example>1</example>
        public int IdClasificacion { get; set; }

        /// <example>1</example>
        public int IdDirector { get; set; }

        /// <example>120</example>
        public int Duracion { get; set; }

        /// <example>2025-08-10</example>
        public DateOnly? FechaEstreno { get; set; }

        /// <example>An epic adventure.</example>
        public string? Sinopsis { get; set; }

        /// <example>[{ "IdIdioma": 1, "Nombre": "Español", "CodigoIso": "es" }, { "IdIdioma": 2, "Nombre": "Inglés", "CodigoIso": "en" }]</example>
        public List<IdiomaDto> Idiomas { get; set; } = new List<IdiomaDto>();

        /// <example>[{ "IdActor": 1, "Rol": "Protagonista", "NombreCompleto": "John Doe" }]</example>
        public List<PeliculaActorDto> Actores { get; set; } = new List<PeliculaActorDto>();
    }

    public class PeliculaCreateDto
    {
        /// <summary>
        /// Título de la película
        /// </summary>
        /// <example>The Great Movie</example>
        public string Titulo { get; set; } = null!;

        /// <summary>
        /// ID del género de la película
        /// </summary>
        /// <example>1</example>
        public int IdGenero { get; set; }

        /// <summary>
        /// ID de la clasificación de la película
        /// </summary>
        /// <example>1</example>
        public int IdClasificacion { get; set; }

        /// <summary>
        /// ID del director de la película
        /// </summary>
        /// <example>1</example>
        public int IdDirector { get; set; }

        /// <summary>
        /// Duración de la película en minutos
        /// </summary>
        /// <example>120</example>
        public int Duracion { get; set; }

        /// <summary>
        /// Fecha de estreno de la película
        /// </summary>
        /// <example>2025-08-10</example>
        public DateOnly? FechaEstreno { get; set; }

        /// <summary>
        /// Sinopsis de la película
        /// </summary>
        /// <example>An epic adventure.</example>
        public string? Sinopsis { get; set; }

        /// <summary>
        /// Lista de IDs de idiomas asociados a la película
        /// </summary>
        /// <example>[1, 2, 3]</example>
        public List<int>? IdIdiomas { get; set; } = new List<int>();
    }

    public class PeliculaUpdateDto
    {
        /// <example>1</example>
        public int IdPelicula { get; set; }

        /// <example>The Great Movie</example>
        public string Titulo { get; set; } = null!;

        /// <example>1</example>
        public int IdGenero { get; set; }

        /// <example>1</example>
        public int IdClasificacion { get; set; }

        /// <example>1</example>
        public int IdDirector { get; set; }

        /// <example>120</example>
        public int Duracion { get; set; }

        /// <example>2025-08-10</example>
        public DateOnly? FechaEstreno { get; set; }

        /// <example>An epic adventure.</example>
        public string? Sinopsis { get; set; }

        /// <summary>
        /// Lista de IDs de idiomas asociados a la película
        /// </summary>
        /// <example>[1, 2, 3]</example>
        public List<int>? IdIdiomas { get; set; } = new List<int>();
    }

    public class IdiomaDto
    {
        /// <example>1</example>
        public int IdIdioma { get; set; }

        /// <example>Español</example>
        public string Nombre { get; set; } = null!;

        /// <example>es</example>
        public string CodigoIso { get; set; } = null!;
    }

    public class PeliculaActorDto
    {
        /// <example>1</example>
        public int IdActor { get; set; }

        /// <example>Protagonista</example>
        public string Rol { get; set; } = null!;

        /// <example>John Doe</example>
        public string NombreCompleto { get; set; } = null!;
    }

    public class ActorPeliculaRequest
    {
        /// <example>1</example>
        public int IdActor { get; set; }

        /// <example>Protagonista</example>
        public string Rol { get; set; } = null!;
    }
}