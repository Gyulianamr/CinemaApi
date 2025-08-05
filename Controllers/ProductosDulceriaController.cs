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
    public class ProductosDulceriaController : ControllerBase
    {
        private readonly TuDbContext _context;

        public ProductosDulceriaController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/ProductosDulceria
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductosDulcerium>>> GetProductosDulceria()
        {
            return await _context.ProductosDulceria
                .Include(pd => pd.IdCategoriaProductoNavigation)
                .Include(pd => pd.DetallesProductosTamanos)
                .ToListAsync();
        }

        // GET: api/ProductosDulceria/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductosDulcerium>> GetProductosDulcerium(int id)
        {
            var productosDulcerium = await _context.ProductosDulceria
                .Include(pd => pd.IdCategoriaProductoNavigation)
                .Include(pd => pd.DetallesProductosTamanos)
                .FirstOrDefaultAsync(pd => pd.IdProducto == id);

            if (productosDulcerium == null)
            {
                return NotFound();
            }

            return productosDulcerium;
        }

        // PUT: api/ProductosDulceria/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProductosDulcerium(int id, ProductosDulcerium productosDulcerium)
        {
            if (id != productosDulcerium.IdProducto)
            {
                return BadRequest("The provided ID does not match the ProductosDulcerium ID.");
            }

            // Validate required fields
            if (string.IsNullOrWhiteSpace(productosDulcerium.Nombre))
            {
                return BadRequest("Nombre is required.");
            }

            // Validate related entities
            if (!await _context.CategoriasProductos.AnyAsync(cp => cp.IdCategoriaProducto == productosDulcerium.IdCategoriaProducto))
            {
                return BadRequest("Invalid IdCategoriaProducto.");
            }

            // Check for duplicate Nombre (excluding current ProductosDulcerium)
            if (await _context.ProductosDulceria.AnyAsync(pd => pd.Nombre == productosDulcerium.Nombre && pd.IdProducto != id))
            {
                return Conflict("A ProductosDulcerium with this Nombre already exists.");
            }

            // Prevent overposting by explicitly setting properties
            var existingProductosDulcerium = await _context.ProductosDulceria.FindAsync(id);
            if (existingProductosDulcerium == null)
            {
                return NotFound();
            }

            existingProductosDulcerium.Nombre = productosDulcerium.Nombre;
            existingProductosDulcerium.IdCategoriaProducto = productosDulcerium.IdCategoriaProducto;

            _context.Entry(existingProductosDulcerium).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductosDulceriumExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // POST: api/ProductosDulceria
        [HttpPost]
        public async Task<ActionResult<ProductosDulcerium>> PostProductosDulcerium(ProductosDulcerium productosDulcerium)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(productosDulcerium.Nombre))
            {
                return BadRequest("Nombre is required.");
            }

            // Validate related entities
            if (!await _context.CategoriasProductos.AnyAsync(cp => cp.IdCategoriaProducto == productosDulcerium.IdCategoriaProducto))
            {
                return BadRequest("Invalid IdCategoriaProducto.");
            }

            // Check for duplicate Nombre
            if (await _context.ProductosDulceria.AnyAsync(pd => pd.Nombre == productosDulcerium.Nombre))
            {
                return Conflict("A ProductosDulcerium with this Nombre already exists.");
            }

            _context.ProductosDulceria.Add(productosDulcerium);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (ProductosDulceriumExists(productosDulcerium.IdProducto))
                {
                    return Conflict();
                }
                throw;
            }

            return CreatedAtAction(nameof(GetProductosDulcerium), new { id = productosDulcerium.IdProducto }, productosDulcerium);
        }

        // DELETE: api/ProductosDulceria/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductosDulcerium(int id)
        {
            var productosDulcerium = await _context.ProductosDulceria.FindAsync(id);
            if (productosDulcerium == null)
            {
                return NotFound();
            }

            // Check for dependent records
            if (await _context.DetallesProductosTamanos.AnyAsync(dpt => dpt.IdProducto == id))
            {
                return BadRequest("Cannot delete ProductosDulcerium with associated DetallesProductosTamanos.");
            }

            _context.ProductosDulceria.Remove(productosDulcerium);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProductosDulceriumExists(int id)
        {
            return _context.ProductosDulceria.Any(e => e.IdProducto == id);
        }
    }
}
