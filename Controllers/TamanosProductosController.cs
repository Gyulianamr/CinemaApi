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
    public class TamanosProductosController : ControllerBase
    {
        private readonly TuDbContext _context;

        public TamanosProductosController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/TamanosProductos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TamanosProducto>>> GetTamanosProductos()
        {
            return await _context.TamanosProductos
                .Include(tp => tp.DetallesProductosTamanos)
                .ToListAsync();
        }

        // GET: api/TamanosProductos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TamanosProducto>> GetTamanosProducto(int id)
        {
            var tamanosProducto = await _context.TamanosProductos
                .Include(tp => tp.DetallesProductosTamanos)
                .FirstOrDefaultAsync(tp => tp.IdTamanoProducto == id);

            if (tamanosProducto == null)
            {
                return NotFound();
            }

            return tamanosProducto;
        }

        // PUT: api/TamanosProductos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTamanosProducto(int id, TamanosProducto tamanosProducto)
        {
            if (id != tamanosProducto.IdTamanoProducto)
            {
                return BadRequest("The provided ID does not match the TamanosProducto ID.");
            }

            // Validate required fields
            if (string.IsNullOrWhiteSpace(tamanosProducto.Nombre))
            {
                return BadRequest("Nombre is required.");
            }

            // Check for duplicate Nombre (excluding current TamanosProducto)
            if (await _context.TamanosProductos.AnyAsync(tp => tp.Nombre == tamanosProducto.Nombre && tp.IdTamanoProducto != id))
            {
                return Conflict("A TamanosProducto with this Nombre already exists.");
            }

            // Prevent overposting by explicitly setting properties
            var existingTamanosProducto = await _context.TamanosProductos.FindAsync(id);
            if (existingTamanosProducto == null)
            {
                return NotFound();
            }

            existingTamanosProducto.Nombre = tamanosProducto.Nombre;

            _context.Entry(existingTamanosProducto).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TamanosProductoExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // POST: api/TamanosProductos
        [HttpPost]
        public async Task<ActionResult<TamanosProducto>> PostTamanosProducto(TamanosProducto tamanosProducto)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(tamanosProducto.Nombre))
            {
                return BadRequest("Nombre is required.");
            }

            // Check for duplicate Nombre
            if (await _context.TamanosProductos.AnyAsync(tp => tp.Nombre == tamanosProducto.Nombre))
            {
                return Conflict("A TamanosProducto with this Nombre already exists.");
            }

            _context.TamanosProductos.Add(tamanosProducto);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (TamanosProductoExists(tamanosProducto.IdTamanoProducto))
                {
                    return Conflict();
                }
                throw;
            }

            return CreatedAtAction(nameof(GetTamanosProducto), new { id = tamanosProducto.IdTamanoProducto }, tamanosProducto);
        }

        // DELETE: api/TamanosProductos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTamanosProducto(int id)
        {
            var tamanosProducto = await _context.TamanosProductos.FindAsync(id);
            if (tamanosProducto == null)
            {
                return NotFound();
            }

            // Check for dependent records
            if (await _context.DetallesProductosTamanos.AnyAsync(dpt => dpt.IdTamanoProducto == id))
            {
                return BadRequest("Cannot delete TamanosProducto with associated DetallesProductosTamanos.");
            }

            _context.TamanosProductos.Remove(tamanosProducto);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TamanosProductoExists(int id)
        {
            return _context.TamanosProductos.Any(e => e.IdTamanoProducto == id);
        }
    }
}
