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
    /// Controlador para gestionar combos de productos
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class CombosController : ControllerBase
    {
        private readonly TuDbContext _context;

        public CombosController(TuDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene todos los combos disponibles
        /// </summary>
        /// <returns>Lista de combos con información básica</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ComboListDto>>> GetCombos()
        {
            return await _context.Combos
                .Include(c => c.ProductosPorCombos)
                .Select(c => new ComboListDto
                {
                    IdCombo = c.IdCombo,
                    Nombre = c.Nombre,
                    Precio = c.Precio,
                    CantidadProductos = c.ProductosPorCombos.Sum(p => p.Cantidad)
                })
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene un combo específico por ID con todos sus detalles
        /// </summary>
        /// <param name="id">ID del combo</param>
        /// <returns>Información detallada del combo</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ComboDetailDto>> GetCombo(int id)
        {
            var combo = await _context.Combos
                .Include(c => c.ProductosPorCombos)
                    .ThenInclude(p => p.IdDetalleProductoTamanoNavigation)
                        .ThenInclude(d => d.IdProductoNavigation)
                .Include(c => c.ProductosPorCombos)
                    .ThenInclude(p => p.IdDetalleProductoTamanoNavigation)
                        .ThenInclude(d => d.IdTamanoProducto)
                .FirstOrDefaultAsync(c => c.IdCombo == id);

            if (combo == null)
            {
                return NotFound(new { Message = $"Combo con ID {id} no encontrado" });
            }

            var result = new ComboDetailDto
            {
                IdCombo = combo.IdCombo,
                Nombre = combo.Nombre,
                Precio = combo.Precio,
                Productos = combo.ProductosPorCombos.Select(p => new ProductoEnComboDto
                {
                    IdProducto = p.IdDetalleProductoTamanoNavigation.IdProducto,
                    NombreProducto = p.IdDetalleProductoTamanoNavigation.IdProductoNavigation.Nombre,
                    Tamano = p.IdDetalleProductoTamanoNavigation.IdTamanoProductoNavigation.Nombre,
                    Cantidad = p.Cantidad,
                    PrecioUnitario = p.IdDetalleProductoTamanoNavigation.Precio
                }).ToList()
            };

            return Ok(result);
        }

        /// <summary>
        /// Actualiza un combo existente
        /// </summary>
        /// <param name="id">ID del combo a actualizar</param>
        /// <param name="comboDto">Datos actualizados del combo</param>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PutCombo(int id, ComboUpdateDto comboDto)
        {
            if (id != comboDto.IdCombo)
            {
                return BadRequest(new { Message = "El ID en la URL no coincide con el ID del combo" });
            }

            var combo = await _context.Combos.FindAsync(id);
            if (combo == null)
            {
                return NotFound();
            }

            combo.Nombre = comboDto.Nombre;
            combo.Precio = comboDto.Precio;

            _context.Entry(combo).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ComboExists(id))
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
        /// Crea un nuevo combo
        /// </summary>
        /// <param name="comboDto">Datos del nuevo combo</param>
        /// <returns>Combo creado</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Combo>> PostCombo(ComboCreateDto comboDto)
        {
            // Validar que el nombre no exista ya
            if (await _context.Combos.AnyAsync(c => c.Nombre == comboDto.Nombre))
            {
                return BadRequest(new { Message = "Ya existe un combo con ese nombre" });
            }

            var combo = new Combo
            {
                Nombre = comboDto.Nombre,
                Precio = comboDto.Precio
            };

            _context.Combos.Add(combo);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCombo", new { id = combo.IdCombo }, combo);
        }

        /// <summary>
        /// Elimina un combo
        /// </summary>
        /// <param name="id">ID del combo a eliminar</param>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteCombo(int id)
        {
            var combo = await _context.Combos
                .Include(c => c.FacturasCombos)
                .Include(c => c.ProductosPorCombos)
                .FirstOrDefaultAsync(c => c.IdCombo == id);

            if (combo == null)
            {
                return NotFound(new { Message = $"Combo con ID {id} no encontrado" });
            }

            // Verificar si tiene facturas asociadas
            if (combo.FacturasCombos.Any())
            {
                return BadRequest(new { Message = "No se puede eliminar el combo porque tiene facturas asociadas" });
            }

            // Eliminar productos asociados primero
            _context.ProductosPorCombos.RemoveRange(combo.ProductosPorCombos);
            _context.Combos.Remove(combo);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ComboExists(int id)
        {
            return _context.Combos.Any(e => e.IdCombo == id);
        }
    }

    // DTOs para Combos
    public class ComboListDto
    {
        /// <example>1</example>
        public int IdCombo { get; set; }

        /// <example>Combo Familiar</example>
        public string Nombre { get; set; }

        /// <example>12.99</example>
        public decimal Precio { get; set; }

        /// <example>5</example>
        public int CantidadProductos { get; set; }
    }

    public class ComboDetailDto
    {
        /// <example>1</example>
        public int IdCombo { get; set; }

        /// <example>Combo Familiar</example>
        public string Nombre { get; set; }

        /// <example>12.99</example>
        public decimal Precio { get; set; }

        public List<ProductoEnComboDto> Productos { get; set; }
    }

    public class ProductoEnComboDto
    {
        /// <example>1</example>
        public int IdProducto { get; set; }

        /// <example>Palomitas</example>
        public string NombreProducto { get; set; }

        /// <example>Grande</example>
        public string Tamano { get; set; }

        /// <example>2</example>
        public int Cantidad { get; set; }

        /// <example>4.50</example>
        public decimal PrecioUnitario { get; set; }
    }

    public class ComboCreateDto
    {
        /// <summary>
        /// Nombre del combo (debe ser único)
        /// </summary>
        /// <example>Combo Pareja</example>
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Nombre { get; set; }

        /// <summary>
        /// Precio total del combo
        /// </summary>
        /// <example>9.99</example>
        [Required]
        [Range(0.01, 1000)]
        public decimal Precio { get; set; }
    }

    public class ComboUpdateDto
    {
        /// <example>1</example>
        [Required]
        public int IdCombo { get; set; }

        /// <example>Combo Familiar Plus</example>
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Nombre { get; set; }

        /// <example>14.99</example>
        [Required]
        [Range(0.01, 1000)]
        public decimal Precio { get; set; }
    }
}