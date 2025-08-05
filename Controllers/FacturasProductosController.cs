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
    public class FacturasProductosController : ControllerBase
    {
        private readonly TuDbContext _context;

        public FacturasProductosController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/FacturasProductos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FacturasProducto>>> GetFacturasProductos()
        {
            return await _context.FacturasProductos
                .Include(fp => fp.IdFacturaNavigation)
                .Include(fp => fp.IdDetalleProductoTamanoNavigation)
                .ToListAsync();
        }

        // GET: api/FacturasProductos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FacturasProducto>> GetFacturasProducto(int id)
        {
            var facturasProducto = await _context.FacturasProductos
                .Include(fp => fp.IdFacturaNavigation)
                .Include(fp => fp.IdDetalleProductoTamanoNavigation)
                .FirstOrDefaultAsync(fp => fp.IdFactura == id);

            if (facturasProducto == null)
            {
                return NotFound();
            }

            return facturasProducto;
        }

        // PUT: api/FacturasProductos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFacturasProducto(int id, FacturasProducto facturasProducto)
        {
            if (id != facturasProducto.IdFactura)
            {
                return BadRequest("The provided ID does not match the FacturasProducto ID.");
            }

            // Validate related entities
            if (!await _context.Facturas.AnyAsync(f => f.IdFactura == facturasProducto.IdFactura))
            {
                return BadRequest("Invalid Factura ID.");
            }

            if (!await _context.DetallesProductosTamanos.AnyAsync(d => d.IdDetalle == facturasProducto.IdDetalleProductoTamano))
            {
                return BadRequest("Invalid DetalleProductoTamano ID.");
            }

            // Prevent overposting by explicitly setting properties
            var existingFacturasProducto = await _context.FacturasProductos.FindAsync(id);
            if (existingFacturasProducto == null)
            {
                return NotFound();
            }

            existingFacturasProducto.IdDetalleProductoTamano = facturasProducto.IdDetalleProductoTamano;
            existingFacturasProducto.Cantidad = facturasProducto.Cantidad;
            existingFacturasProducto.PrecioUnitario = facturasProducto.PrecioUnitario;
            existingFacturasProducto.Subtotal = facturasProducto.Subtotal;

            _context.Entry(existingFacturasProducto).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FacturasProductoExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // POST: api/FacturasProductos
        [HttpPost]
        public async Task<ActionResult<FacturasProducto>> PostFacturasProducto(FacturasProducto facturasProducto)
        {
            // Validate related entities
            if (!await _context.Facturas.AnyAsync(f => f.IdFactura == facturasProducto.IdFactura))
            {
                return BadRequest("Invalid Factura ID.");
            }

            if (!await _context.DetallesProductosTamanos.AnyAsync(d => d.IdDetalle == facturasProducto.IdDetalleProductoTamano))
            {
                return BadRequest("Invalid DetalleProductoTamano ID.");
            }

            // Validate business logic
            if (facturasProducto.Cantidad <= 0)
            {
                return BadRequest("Cantidad must be greater than zero.");
            }

            if (facturasProducto.PrecioUnitario <= 0)
            {
                return BadRequest("PrecioUnitario must be greater than zero.");
            }

            // Calculate Subtotal
            facturasProducto.Subtotal = facturasProducto.Cantidad * facturasProducto.PrecioUnitario;

            _context.FacturasProductos.Add(facturasProducto);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (FacturasProductoExists(facturasProducto.IdFactura))
                {
                    return Conflict();
                }
                throw;
            }

            return CreatedAtAction(nameof(GetFacturasProducto), new { id = facturasProducto.IdFactura }, facturasProducto);
        }

        // DELETE: api/FacturasProductos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFacturasProducto(int id)
        {
            var facturasProducto = await _context.FacturasProductos.FindAsync(id);
            if (facturasProducto == null)
            {
                return NotFound();
            }

            _context.FacturasProductos.Remove(facturasProducto);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool FacturasProductoExists(int id)
        {
            return _context.FacturasProductos.Any(e => e.IdFactura == id);
        }
    }
}