using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CinemaApi.Models;

namespace CinemaApi.Controllers
{
    /// <summary>
    /// Controlador para gestionar los detalles de productos con sus tamaños y precios
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class DetallesProductosTamanosController : ControllerBase
    {
        private readonly TuDbContext _context;

        public DetallesProductosTamanosController(TuDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene todos los detalles de productos con tamaños
        /// </summary>
        /// <returns>Lista de detalles de productos con tamaños</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<DetalleProductoTamanoDto>>> GetDetallesProductosTamanos()
        {
            return await _context.DetallesProductosTamanos
                .Include(d => d.IdProductoNavigation)
                .Include(d => d.IdTamanoProductoNavigation)
                .Select(d => new DetalleProductoTamanoDto
                {
                    IdDetalle = d.IdDetalle,
                    IdProducto = d.IdProducto,
                    NombreProducto = d.IdProductoNavigation.Nombre,
                    IdTamanoProducto = d.IdTamanoProducto,
                    Tamano = d.IdTamanoProductoNavigation.Nombre,
                    Precio = d.Precio,
                    Stock = d.Stock,
                    Disponible = d.Stock > 0
                })
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene un detalle específico por ID
        /// </summary>
        /// <param name="id">ID del detalle</param>
        /// <returns>Detalle completo del producto con tamaño</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DetalleProductoTamanoDetailDto>> GetDetalleProductoTamano(int id)
        {
            var detalle = await _context.DetallesProductosTamanos
                .Include(d => d.IdProductoNavigation)
                .Include(d => d.IdTamanoProductoNavigation)
                .FirstOrDefaultAsync(d => d.IdDetalle == id);

            if (detalle == null)
            {
                return NotFound(new { Message = $"Detalle con ID {id} no encontrado" });
            }

            var result = new DetalleProductoTamanoDetailDto
            {
                
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene todos los tamaños disponibles para un producto específico
        /// </summary>
        /// <param name="idProducto">ID del producto</param>
        /// <returns>Lista de tamaños disponibles para el producto</returns>
        [HttpGet("PorProducto/{idProducto}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<DetalleProductoTamanoDto>>> GetTamanosPorProducto(int idProducto)
        {
            if (!await _context.ProductosDulceria.AnyAsync(p => p.IdProducto == idProducto))
            {
                return NotFound(new { Message = $"Producto con ID {idProducto} no encontrado" });
            }

            return await _context.DetallesProductosTamanos
                .Where(d => d.IdProducto == idProducto)
                .Include(d => d.IdTamanoProductoNavigation)
                .Select(d => new DetalleProductoTamanoDto
                {
                    IdDetalle = d.IdDetalle,
                    IdProducto = d.IdProducto,
                    IdTamanoProducto = d.IdTamanoProducto,
                    Tamano = d.IdTamanoProductoNavigation.Nombre,
                    Precio = d.Precio,
                    Stock = d.Stock,
                    Disponible = d.Stock > 0
                })
                .ToListAsync();
        }

        /// <summary>
        /// Actualiza un detalle de producto con tamaño
        /// </summary>
        /// <param name="id">ID del detalle</param>
        /// <param name="detalleDto">Datos actualizados</param>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PutDetalleProductoTamano(int id, DetalleProductoTamanoUpdateDto detalleDto)
        {
            if (id != detalleDto.IdDetalle)
            {
                return BadRequest(new { Message = "El ID en la URL no coincide con el ID del detalle" });
            }

            var detalle = await _context.DetallesProductosTamanos.FindAsync(id);
            if (detalle == null)
            {
                return NotFound();
            }

            // Validar que el tamaño existe
            if (!await _context.TamanosProductos.AnyAsync(t => t.IdTamanoProducto == detalleDto.IdTamanoProducto))
            {
                return BadRequest(new { Message = "El tamaño especificado no existe" });
            }

            detalle.IdTamanoProducto = detalleDto.IdTamanoProducto;
            detalle.Precio = detalleDto.Precio;
            detalle.Stock = detalleDto.Stock;

            _context.Entry(detalle).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DetalleProductoTamanoExists(id))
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

        /// <summary>
        /// Crea un nuevo detalle de producto con tamaño
        /// </summary>
        /// <param name="detalleDto">Datos del nuevo detalle</param>
        /// <returns>Detalle creado</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<DetallesProductosTamano>> PostDetalleProductoTamano(DetalleProductoTamanoCreateDto detalleDto)
        {
            // Validar que el producto existe
            if (!await _context.ProductosDulceria.AnyAsync(p => p.IdProducto == detalleDto.IdProducto))
            {
                return BadRequest(new { Message = "El producto especificado no existe" });
            }

            // Validar que el tamaño existe
            if (!await _context.TamanosProductos.AnyAsync(t => t.IdTamanoProducto == detalleDto.IdTamanoProducto))
            {
                return BadRequest(new { Message = "El tamaño especificado no existe" });
            }

            // Validar que no exista ya esta combinación de producto y tamaño
            if (await _context.DetallesProductosTamanos.AnyAsync(d =>
                d.IdProducto == detalleDto.IdProducto &&
                d.IdTamanoProducto == detalleDto.IdTamanoProducto))
            {
                return BadRequest(new { Message = "Ya existe esta combinación de producto y tamaño" });
            }

            var detalle = new DetallesProductosTamano
            {
                IdProducto = detalleDto.IdProducto,
                IdTamanoProducto = detalleDto.IdTamanoProducto,
                Precio = detalleDto.Precio,
                Stock = detalleDto.Stock
            };

            _context.DetallesProductosTamanos.Add(detalle);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetDetalleProductoTamano", new { id = detalle.IdDetalle }, detalle);
        }

        /// <summary>
        /// Actualiza el stock de un producto-tamaño
        /// </summary>
        /// <param name="id">ID del detalle</param>
        /// <param name="stockDto">Datos del nuevo stock</param>
        [HttpPatch("{id}/Stock")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateStock(int id, UpdateStockDto stockDto)
        {
            var detalle = await _context.DetallesProductosTamanos.FindAsync(id);
            if (detalle == null)
            {
                return NotFound(new { Message = $"Detalle con ID {id} no encontrado" });
            }

            detalle.Stock = stockDto.NuevoStock;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Elimina un detalle de producto con tamaño
        /// </summary>
        /// <param name="id">ID del detalle a eliminar</param>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteDetalleProductoTamano(int id)
        {
            var detalle = await _context.DetallesProductosTamanos
                .Include(d => d.FacturasProductos)
                .Include(d => d.ProductosPorCombos)
                .FirstOrDefaultAsync(d => d.IdDetalle == id);

            if (detalle == null)
            {
                return NotFound(new { Message = $"Detalle con ID {id} no encontrado" });
            }

            // Verificar si está incluido en facturas o combos
            if (detalle.FacturasProductos.Any() || detalle.ProductosPorCombos.Any())
            {
                return BadRequest(new
                {
                    Message = "No se puede eliminar este detalle porque está relacionado con facturas o combos"
                });
            }

            _context.DetallesProductosTamanos.Remove(detalle);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool DetalleProductoTamanoExists(int id)
        {
            return _context.DetallesProductosTamanos.Any(e => e.IdDetalle == id);
        }
    }

    // DTOs para DetallesProductosTamano
    public class DetalleProductoTamanoDto
    {
        public int IdDetalle { get; set; }
        public int IdProducto { get; set; }
        public string NombreProducto { get; set; }
        public int IdTamanoProducto { get; set; }
        public string Tamano { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public bool Disponible { get; set; }
    }

    public class DetalleProductoTamanoDetailDto
    {
        public int IdDetalle { get; set; }
    
        public TamanoProductoDto Tamano { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public bool Disponible { get; set; }
    }

    public class DetalleProductoTamanoCreateDto
    {
        [Required]
        public int IdProducto { get; set; }

        [Required]
        public int IdTamanoProducto { get; set; }

        [Required]
        [Range(0.01, 1000)]
        public decimal Precio { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int Stock { get; set; }
    }

    public class DetalleProductoTamanoUpdateDto
    {
        [Required]
        public int IdDetalle { get; set; }

        [Required]
        public int IdTamanoProducto { get; set; }

        [Required]
        [Range(0.01, 1000)]
        public decimal Precio { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int Stock { get; set; }
    }

    public class UpdateStockDto
    {
        [Required]
        [Range(0, int.MaxValue)]
        public int NuevoStock { get; set; }
    }

    

    public class TamanoProductoDto
    {
        public int IdTamanoProducto { get; set; }
        public string Nombre { get; set; }
    }
}

