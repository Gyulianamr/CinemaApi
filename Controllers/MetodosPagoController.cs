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
    public class MetodosPagoController : ControllerBase
    {
        private readonly TuDbContext _context;

        public MetodosPagoController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/MetodosPago
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MetodosPago>>> GetMetodosPagos()
        {
            try
            {
                return await _context.MetodosPagos
                    .Include(m => m.Facturas)
                    .OrderBy(m => m.Nombre)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Error al recuperar los métodos de pago", error = ex.Message });
            }
        }

        // GET: api/MetodosPago/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MetodosPago>> GetMetodosPago(int id)
        {
            try
            {
                var metodoPago = await _context.MetodosPagos
                    .Include(m => m.Facturas)
                    .FirstOrDefaultAsync(m => m.IdMetodoPago == id);

                if (metodoPago == null)
                {
                    return NotFound(new { message = $"Método de pago con ID {id} no encontrado" });
                }

                return metodoPago;
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al recuperar el método de pago con ID {id}", error = ex.Message });
            }
        }

        // GET: api/MetodosPago/5/Facturas
        [HttpGet("{id}/Facturas")]
        public async Task<ActionResult<IEnumerable<Factura>>> GetFacturasPorMetodoPago(int id)
        {
            try
            {
                var metodoPago = await _context.MetodosPagos
                    .Include(m => m.Facturas)
                    .FirstOrDefaultAsync(m => m.IdMetodoPago == id);

                if (metodoPago == null)
                {
                    return NotFound(new { message = $"Método de pago con ID {id} no encontrado" });
                }

                return Ok(metodoPago.Facturas);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al recuperar las facturas del método de pago con ID {id}", error = ex.Message });
            }
        }

        // PUT: api/MetodosPago/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMetodosPago(int id, MetodosPago metodosPago)
        {
            try
            {
                if (id != metodosPago.IdMetodoPago)
                {
                    return BadRequest(new { message = "El ID en la URL no coincide con el ID en el cuerpo de la solicitud" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (string.IsNullOrWhiteSpace(metodosPago.Nombre))
                {
                    return BadRequest(new { message = "El nombre del método de pago es requerido" });
                }

                // Validar nombre único
                var nombreExiste = await _context.MetodosPagos
                    .AnyAsync(m => m.Nombre.ToLower() == metodosPago.Nombre.ToLower() && m.IdMetodoPago != id);

                if (nombreExiste)
                {
                    return Conflict(new { message = "Ya existe un método de pago con ese nombre" });
                }

                _context.Entry(metodosPago).State = EntityState.Modified;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MetodosPagoExists(id))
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
                    new { message = $"Error al actualizar el método de pago con ID {id}", error = ex.Message });
            }
        }

        // POST: api/MetodosPago
        [HttpPost]
        public async Task<ActionResult<MetodosPago>> PostMetodosPago(MetodosPago metodosPago)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (string.IsNullOrWhiteSpace(metodosPago.Nombre))
                {
                    return BadRequest(new { message = "El nombre del método de pago es requerido" });
                }

                // Validar nombre único
                var nombreExiste = await _context.MetodosPagos
                    .AnyAsync(m => m.Nombre.ToLower() == metodosPago.Nombre.ToLower());

                if (nombreExiste)
                {
                    return Conflict(new { message = "Ya existe un método de pago con ese nombre" });
                }

                _context.MetodosPagos.Add(metodosPago);
                await _context.SaveChangesAsync();

                return CreatedAtAction("GetMetodosPago",
                    new { id = metodosPago.IdMetodoPago },
                    metodosPago);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Error al crear el método de pago", error = ex.Message });
            }
        }

        // DELETE: api/MetodosPago/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMetodosPago(int id)
        {
            try
            {
                var metodoPago = await _context.MetodosPagos
                    .Include(m => m.Facturas)
                    .FirstOrDefaultAsync(m => m.IdMetodoPago == id);

                if (metodoPago == null)
                {
                    return NotFound(new { message = $"Método de pago con ID {id} no encontrado" });
                }

                if (metodoPago.Facturas.Any())
                {
                    return BadRequest(new
                    {
                        message = "No se puede eliminar el método de pago porque tiene facturas asociadas",
                        facturasAsociadas = metodoPago.Facturas.Count
                    });
                }

                _context.MetodosPagos.Remove(metodoPago);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = $"Error al eliminar el método de pago con ID {id}", error = ex.Message });
            }
        }

        private bool MetodosPagoExists(int id)
        {
            return _context.MetodosPagos.Any(e => e.IdMetodoPago == id);
        }
    }
}