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
    public class CategoriasProductosController : ControllerBase
    {
        private readonly TuDbContext _context;

        public CategoriasProductosController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/CategoriasProductos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoriasProducto>>> GetCategoriasProductos()
        {
            try
            {
                return await _context.CategoriasProductos
                    .Include(c => c.ProductosDulceria)
                    .OrderBy(c => c.Nombre)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Error al recuperar las categorías de productos", error = ex.Message });
            }
        }

        // GET: api/CategoriasProductos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoriasProducto>> GetCategoriasProducto(int id)
        {
            try
            {
                var categoriaProducto = await _context.CategoriasProductos
                    .Include(c => c.ProductosDulceria)
                    .FirstOrDefaultAsync(c => c.IdCategoriaProducto == id);

                if (categoriaProducto == null)
                {
                    return NotFound(new { message = $"Categoría de producto con ID {id} no encontrada" });
                }

                return categoriaProducto;
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al recuperar la categoría de producto con ID {id}", error = ex.Message });
            }
        }

        // GET: api/CategoriasProductos/5/Productos
        [HttpGet("{id}/Productos")]
        public async Task<ActionResult<IEnumerable<ProductosDulcerium>>> GetProductosPorCategoria(int id)
        {
            try
            {
                var categoria = await _context.CategoriasProductos
                    .Include(c => c.ProductosDulceria)
                    .FirstOrDefaultAsync(c => c.IdCategoriaProducto == id);

                if (categoria == null)
                {
                    return NotFound(new { message = $"Categoría de producto con ID {id} no encontrada" });
                }

                return Ok(categoria.ProductosDulceria);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al recuperar los productos de la categoría con ID {id}", error = ex.Message });
            }
        }

        // PUT: api/CategoriasProductos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategoriasProducto(int id, CategoriasProducto categoriasProducto)
        {
            try
            {
                if (id != categoriasProducto.IdCategoriaProducto)
                {
                    return BadRequest(new { message = "El ID en la URL no coincide con el ID en el cuerpo de la solicitud" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (string.IsNullOrWhiteSpace(categoriasProducto.Nombre))
                {
                    return BadRequest(new { message = "El nombre de la categoría es requerido" });
                }

                // Validar nombre único
                var nombreExiste = await _context.CategoriasProductos
                    .AnyAsync(c => c.Nombre.ToLower() == categoriasProducto.Nombre.ToLower() && c.IdCategoriaProducto != id);

                if (nombreExiste)
                {
                    return Conflict(new { message = "Ya existe una categoría con ese nombre" });
                }

                _context.Entry(categoriasProducto).State = EntityState.Modified;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoriasProductoExists(id))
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
                    new { message = $"Error al actualizar la categoría de producto con ID {id}", error = ex.Message });
            }
        }

        // POST: api/CategoriasProductos
        [HttpPost]
        public async Task<ActionResult<CategoriasProducto>> PostCategoriasProducto(CategoriasProducto categoriasProducto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (string.IsNullOrWhiteSpace(categoriasProducto.Nombre))
                {
                    return BadRequest(new { message = "El nombre de la categoría es requerido" });
                }

                // Validar nombre único
                var nombreExiste = await _context.CategoriasProductos
                    .AnyAsync(c => c.Nombre.ToLower() == categoriasProducto.Nombre.ToLower());

                if (nombreExiste)
                {
                    return Conflict(new { message = "Ya existe una categoría con ese nombre" });
                }

                _context.CategoriasProductos.Add(categoriasProducto);
                await _context.SaveChangesAsync();

                return CreatedAtAction("GetCategoriasProducto",
                    new { id = categoriasProducto.IdCategoriaProducto },
                    categoriasProducto);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Error al crear la categoría de producto", error = ex.Message });
            }
        }

        // DELETE: api/CategoriasProductos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategoriasProducto(int id)
        {
            try
            {
                var categoriasProducto = await _context.CategoriasProductos
                    .Include(c => c.ProductosDulceria)
                    .FirstOrDefaultAsync(c => c.IdCategoriaProducto == id);

                if (categoriasProducto == null)
                {
                    return NotFound(new { message = $"Categoría de producto con ID {id} no encontrada" });
                }

                if (categoriasProducto.ProductosDulceria.Any())
                {
                    return BadRequest(new
                    {
                        message = "No se puede eliminar la categoría porque tiene productos asociados",
                        productosAsociados = categoriasProducto.ProductosDulceria.Count
                    });
                }

                _context.CategoriasProductos.Remove(categoriasProducto);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al eliminar la categoría de producto con ID {id}", error = ex.Message });
            }
        }

        private bool CategoriasProductoExists(int id)
        {
            return _context.CategoriasProductos.Any(e => e.IdCategoriaProducto == id);
        }
    }
}