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
    public class ProductosPorCombosController : ControllerBase
    {
        private readonly TuDbContext _context;

        public ProductosPorCombosController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/ProductosPorCombos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductosPorCombo>>> GetProductosPorCombos()
        {
            return await _context.ProductosPorCombos
                .Include(ppc => ppc.IdComboNavigation)
                .Include(ppc => ppc.IdDetalleProductoTamanoNavigation)
                .ThenInclude(dpt => dpt.IdProductoNavigation)
                .Include(ppc => ppc.IdDetalleProductoTamanoNavigation)
                .ThenInclude(dpt => dpt.IdTamanoProductoNavigation)
                .ToListAsync();
        }

        // GET: api/ProductosPorCombos/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductosPorCombo>> GetProductosPorCombo(int id)
        {
            var productosPorCombo = await _context.ProductosPorCombos
                .Include(ppc => ppc.IdComboNavigation)
                .Include(ppc => ppc.IdDetalleProductoTamanoNavigation)
                .ThenInclude(dpt => dpt.IdProductoNavigation)
                .Include(ppc => ppc.IdDetalleProductoTamanoNavigation)
                .ThenInclude(dpt => dpt.IdTamanoProductoNavigation)
                .FirstOrDefaultAsync(ppc => ppc.IdProductoPorCombo == id);

            if (productosPorCombo == null)
            {
                return NotFound();
            }

            return productosPorCombo;
        }

        // PUT: api/ProductosPorCombos/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProductosPorCombo(int id, ProductosPorCombo productosPorCombo)
        {
            if (id != productosPorCombo.IdProductoPorCombo)
            {
                return BadRequest("The provided ID does not match the ProductosPorCombo ID.");
            }

            // Validate related entities
            if (!await _context.Combos.AnyAsync(c => c.IdCombo == productosPorCombo.IdCombo))
            {
                return BadRequest("Invalid Combo ID.");
            }

            if (!await _context.DetallesProductosTamanos.AnyAsync(dpt => dpt.IdDetalle == productosPorCombo.IdDetalleProductoTamano))
            {
                return BadRequest("Invalid DetalleProductoTamano ID.");
            }

            // Validate business logic
            if (productosPorCombo.Cantidad <= 0)
            {
                return BadRequest("Cantidad must be greater than zero.");
            }

            // Prevent overposting by explicitly setting properties
            var existingProductosPorCombo = await _context.ProductosPorCombos.FindAsync(id);
            if (existingProductosPorCombo == null)
            {
                return NotFound();
            }

            existingProductosPorCombo.IdCombo = productosPorCombo.IdCombo;
            existingProductosPorCombo.IdDetalleProductoTamano = productosPorCombo.IdDetalleProductoTamano;
            existingProductosPorCombo.Cantidad = productosPorCombo.Cantidad;

            _context.Entry(existingProductosPorCombo).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductosPorComboExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // POST: api/ProductosPorCombos
        [HttpPost]
        public async Task<ActionResult<ProductosPorCombo>> PostProductosPorCombo(ProductosPorCombo productosPorCombo)
        {
            // Validate related entities
            if (!await _context.Combos.AnyAsync(c => c.IdCombo == productosPorCombo.IdCombo))
            {
                return BadRequest("Invalid Combo ID.");
            }

            if (!await _context.DetallesProductosTamanos.AnyAsync(dpt => dpt.IdDetalle == productosPorCombo.IdDetalleProductoTamano))
            {
                return BadRequest("Invalid DetalleProductoTamano ID.");
            }

            // Validate business logic
            if (productosPorCombo.Cantidad <= 0)
            {
                return BadRequest("Cantidad must be greater than zero.");
            }

            // Check for existing relationship
            if (await _context.ProductosPorCombos.AnyAsync(ppc => ppc.IdCombo == productosPorCombo.IdCombo && ppc.IdDetalleProductoTamano == productosPorCombo.IdDetalleProductoTamano))
            {
                return Conflict("The Combo-Producto relationship already exists.");
            }

            // Validate stock availability
            var detalleProducto = await _context.DetallesProductosTamanos
                .FirstOrDefaultAsync(dpt => dpt.IdDetalle == productosPorCombo.IdDetalleProductoTamano);
            if (detalleProducto != null && detalleProducto.Stock < productosPorCombo.Cantidad)
            {
                return BadRequest("Insufficient stock for the specified DetalleProductoTamano.");
            }

            _context.ProductosPorCombos.Add(productosPorCombo);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (ProductosPorComboExists(productosPorCombo.IdProductoPorCombo))
                {
                    return Conflict();
                }
                throw;
            }

            return CreatedAtAction(nameof(GetProductosPorCombo), new { id = productosPorCombo.IdProductoPorCombo }, productosPorCombo);
        }

        // DELETE: api/ProductosPorCombos/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductosPorCombo(int id)
        {
            var productosPorCombo = await _context.ProductosPorCombos.FindAsync(id);
            if (productosPorCombo == null)
            {
                return NotFound();
            }

            // Check for dependent records (e.g., FacturasCombos)
            if (await _context.FacturasCombos.AnyAsync(fc => fc.IdCombo == productosPorCombo.IdCombo))
            {
                return BadRequest("Cannot delete ProductosPorCombo with associated FacturasCombos.");
            }

            _context.ProductosPorCombos.Remove(productosPorCombo);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProductosPorComboExists(int id)
        {
            return _context.ProductosPorCombos.Any(e => e.IdProductoPorCombo == id);
        }
    }
}
