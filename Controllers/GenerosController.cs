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
    public class GenerosController : ControllerBase
    {
        private readonly TuDbContext _context;

        public GenerosController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/Generos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GenerosPelicula>>> GetGeneros()
        {
            try
            {
                return await _context.GenerosPeliculas
                    .Include(g => g.Peliculas)
                    .OrderBy(g => g.Nombre)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Error al recuperar los géneros de películas", error = ex.Message });
            }
        }

        // GET: api/Generos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<GenerosPelicula>> GetGenero(int id)
        {
            try
            {
                var genero = await _context.GenerosPeliculas
                    .Include(g => g.Peliculas)
                    .FirstOrDefaultAsync(g => g.IdGenero == id);

                if (genero == null)
                {
                    return NotFound(new { message = $"Género con ID {id} no encontrado" });
                }

                return genero;
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al recuperar el género con ID {id}", error = ex.Message });
            }
        }

        // GET: api/Generos/5/Peliculas
        [HttpGet("{id}/Peliculas")]
        public async Task<ActionResult<IEnumerable<Pelicula>>> GetPeliculasPorGenero(int id)
        {
            try
            {
                var genero = await _context.GenerosPeliculas
                    .Include(g => g.Peliculas)
                    .FirstOrDefaultAsync(g => g.IdGenero == id);

                if (genero == null)
                {
                    return NotFound(new { message = $"Género con ID {id} no encontrado" });
                }

                return Ok(genero.Peliculas);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al recuperar las películas del género con ID {id}", error = ex.Message });
            }
        }

        // PUT: api/Generos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutGenero(int id, GenerosPelicula genero)
        {
            try
            {
                if (id != genero.IdGenero)
                {
                    return BadRequest(new { message = "El ID en la URL no coincide con el ID en el cuerpo de la solicitud" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (string.IsNullOrWhiteSpace(genero.Nombre))
                {
                    return BadRequest(new { message = "El nombre del género es requerido" });
                }

                // Verificar si el nombre ya existe
                var nombreExiste = await _context.GenerosPeliculas
                    .AnyAsync(g => g.Nombre.ToLower() == genero.Nombre.ToLower() && g.IdGenero != id);

                if (nombreExiste)
                {
                    return Conflict(new { message = "Ya existe un género con ese nombre" });
                }

                _context.Entry(genero).State = EntityState.Modified;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GeneroExists(id))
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
                    new { message = $"Error al actualizar el género con ID {id}", error = ex.Message });
            }
        }

        // POST: api/Generos
        [HttpPost]
        public async Task<ActionResult<GenerosPelicula>> PostGenero(GenerosPelicula genero)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (string.IsNullOrWhiteSpace(genero.Nombre))
                {
                    return BadRequest(new { message = "El nombre del género es requerido" });
                }

                // Verificar si el nombre ya existe
                var nombreExiste = await _context.GenerosPeliculas
                    .AnyAsync(g => g.Nombre.ToLower() == genero.Nombre.ToLower());

                if (nombreExiste)
                {
                    return Conflict(new { message = "Ya existe un género con ese nombre" });
                }

                _context.GenerosPeliculas.Add(genero);
                await _context.SaveChangesAsync();

                return CreatedAtAction("GetGenero", new { id = genero.IdGenero }, genero);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Error al crear el género", error = ex.Message });
            }
        }

        // DELETE: api/Generos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGenero(int id)
        {
            try
            {
                var genero = await _context.GenerosPeliculas
                    .Include(g => g.Peliculas)
                    .FirstOrDefaultAsync(g => g.IdGenero == id);

                if (genero == null)
                {
                    return NotFound(new { message = $"Género con ID {id} no encontrado" });
                }

                // Verificar si hay películas asociadas
                if (genero.Peliculas.Any())
                {
                    return BadRequest(new
                    {
                        message = "No se puede eliminar el género porque tiene películas asociadas",
                        peliculasAsociadas = genero.Peliculas.Select(p => p.Titulo)
                    });
                }

                _context.GenerosPeliculas.Remove(genero);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al eliminar el género con ID {id}", error = ex.Message });
            }
        }

        private bool GeneroExists(int id)
        {
            return _context.GenerosPeliculas.Any(e => e.IdGenero == id);
        }
    }
}