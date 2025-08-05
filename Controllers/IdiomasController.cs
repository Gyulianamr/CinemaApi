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
    public class IdiomasController : ControllerBase
    {
        private readonly TuDbContext _context;

        public IdiomasController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/Idiomas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Idioma>>> GetIdiomas()
        {
            try
            {
                return await _context.Idiomas
                    .Include(i => i.Funciones)
                    .Include(i => i.IdPeliculas)
                    .OrderBy(i => i.Nombre)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Error al recuperar los idiomas", error = ex.Message });
            }
        }

        // GET: api/Idiomas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Idioma>> GetIdioma(int id)
        {
            try
            {
                var idioma = await _context.Idiomas
                    .Include(i => i.Funciones)
                    .Include(i => i.IdPeliculas)
                    .FirstOrDefaultAsync(i => i.IdIdioma == id);

                if (idioma == null)
                {
                    return NotFound(new { message = $"Idioma con ID {id} no encontrado" });
                }

                return idioma;
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al recuperar el idioma con ID {id}", error = ex.Message });
            }
        }

        // GET: api/Idiomas/5/Peliculas
        [HttpGet("{id}/Peliculas")]
        public async Task<ActionResult<IEnumerable<Pelicula>>> GetPeliculasPorIdioma(int id)
        {
            try
            {
                var idioma = await _context.Idiomas
                    .Include(i => i.IdPeliculas)
                    .FirstOrDefaultAsync(i => i.IdIdioma == id);

                if (idioma == null)
                {
                    return NotFound(new { message = $"Idioma con ID {id} no encontrado" });
                }

                return Ok(idioma.IdPeliculas);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al recuperar las películas del idioma con ID {id}", error = ex.Message });
            }
        }

        // GET: api/Idiomas/5/Funciones
        [HttpGet("{id}/Funciones")]
        public async Task<ActionResult<IEnumerable<Funcione>>> GetFuncionesPorIdioma(int id)
        {
            try
            {
                var idioma = await _context.Idiomas
                    .Include(i => i.Funciones)
                    .FirstOrDefaultAsync(i => i.IdIdioma == id);

                if (idioma == null)
                {
                    return NotFound(new { message = $"Idioma con ID {id} no encontrado" });
                }

                return Ok(idioma.Funciones);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al recuperar las funciones del idioma con ID {id}", error = ex.Message });
            }
        }

        // PUT: api/Idiomas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutIdioma(int id, Idioma idioma)
        {
            try
            {
                if (id != idioma.IdIdioma)
                {
                    return BadRequest(new { message = "El ID en la URL no coincide con el ID en el cuerpo de la solicitud" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (string.IsNullOrWhiteSpace(idioma.Nombre) || string.IsNullOrWhiteSpace(idioma.CodigoIso))
                {
                    return BadRequest(new { message = "Nombre y Código ISO son campos requeridos" });
                }

                // Validar unicidad del nombre y código ISO
                var nombreExiste = await _context.Idiomas
                    .AnyAsync(i => i.Nombre.ToLower() == idioma.Nombre.ToLower() && i.IdIdioma != id);

                var codigoExiste = await _context.Idiomas
                    .AnyAsync(i => i.CodigoIso.ToLower() == idioma.CodigoIso.ToLower() && i.IdIdioma != id);

                if (nombreExiste)
                {
                    return Conflict(new { message = "Ya existe un idioma con ese nombre" });
                }

                if (codigoExiste)
                {
                    return Conflict(new { message = "Ya existe un idioma con ese código ISO" });
                }

                _context.Entry(idioma).State = EntityState.Modified;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!IdiomaExists(id))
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
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al actualizar el idioma con ID {id}", error = ex.Message });
            }
        }

        // POST: api/Idiomas
        [HttpPost]
        public async Task<ActionResult<Idioma>> PostIdioma(Idioma idioma)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (string.IsNullOrWhiteSpace(idioma.Nombre) || string.IsNullOrWhiteSpace(idioma.CodigoIso))
                {
                    return BadRequest(new { message = "Nombre y Código ISO son campos requeridos" });
                }

                // Validar unicidad del nombre y código ISO
                var nombreExiste = await _context.Idiomas
                    .AnyAsync(i => i.Nombre.ToLower() == idioma.Nombre.ToLower());

                var codigoExiste = await _context.Idiomas
                    .AnyAsync(i => i.CodigoIso.ToLower() == idioma.CodigoIso.ToLower());

                if (nombreExiste)
                {
                    return Conflict(new { message = "Ya existe un idioma con ese nombre" });
                }

                if (codigoExiste)
                {
                    return Conflict(new { message = "Ya existe un idioma con ese código ISO" });
                }

                _context.Idiomas.Add(idioma);
                await _context.SaveChangesAsync();

                return CreatedAtAction("GetIdioma", new { id = idioma.IdIdioma }, idioma);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Error al crear el idioma", error = ex.Message });
            }
        }

        // DELETE: api/Idiomas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteIdioma(int id)
        {
            try
            {
                var idioma = await _context.Idiomas
                    .Include(i => i.Funciones)
                    .Include(i => i.IdPeliculas)
                    .FirstOrDefaultAsync(i => i.IdIdioma == id);

                if (idioma == null)
                {
                    return NotFound(new { message = $"Idioma con ID {id} no encontrado" });
                }

                // Verificar si hay películas o funciones asociadas
                if (idioma.IdPeliculas.Any() || idioma.Funciones.Any())
                {
                    var relacionadas = new
                    {
                        peliculas = idioma.IdPeliculas.Select(p => p.Titulo),
                        funciones = idioma.Funciones.Select(f => f.IdFuncion)
                    };

                    return BadRequest(new
                    {
                        message = "No se puede eliminar el idioma porque tiene películas o funciones asociadas",
                        relaciones = relacionadas
                    });
                }

                _context.Idiomas.Remove(idioma);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al eliminar el idioma con ID {id}", error = ex.Message });
            }
        }

        private bool IdiomaExists(int id)
        {
            return _context.Idiomas.Any(e => e.IdIdioma == id);
        }
    }
}