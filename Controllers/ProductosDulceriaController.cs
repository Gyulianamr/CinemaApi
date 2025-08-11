using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.RegularExpressions;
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

        // DTO for retrieving ProductosDulcerium
        public class ProductosDulceriaDTO
        {
            public int IdProducto { get; set; }

            [Required(ErrorMessage = "Nombre is required.")]
            [StringLength(100, ErrorMessage = "Nombre cannot exceed 100 characters.")]
            public string Nombre { get; set; } = null!;

            public int IdCategoriaProducto { get; set; }

            public string CategoriaNombre { get; set; } = null!;

            [Url(ErrorMessage = "Imagen must be a valid URL if provided.")]
            public string? Imagen { get; set; }

            public List<DetallesProductosTamanoDTO> DetallesProductosTamanos { get; set; } = new List<DetallesProductosTamanoDTO>();
        }

        // DTO for DetallesProductosTamano
        public class DetallesProductosTamanoDTO
        {
            public int IdDetalle { get; set; }

            public int IdTamanoProducto { get; set; }

            public string TamanoNombre { get; set; } = null!;

            [Range(0, 999999.99, ErrorMessage = "Precio must be between 0 and 999999.99.")]
            public decimal Precio { get; set; }

            [Range(0, int.MaxValue, ErrorMessage = "Stock must be a non-negative number.")]
            public int Stock { get; set; }
        }

        // DTO for creating a ProductosDulcerium
        public class ProductosDulceriaCreateDTO
        {
            [Required(ErrorMessage = "Nombre is required.")]
            [StringLength(100, ErrorMessage = "Nombre cannot exceed 100 characters.")]
            public string Nombre { get; set; } = null!;

            [Required(ErrorMessage = "IdCategoriaProducto is required.")]
            public int IdCategoriaProducto { get; set; }

            [Url(ErrorMessage = "Imagen must be a valid URL if provided.")]
            public string? Imagen { get; set; }
        }

        // DTO for updating a ProductosDulcerium
        public class ProductosDulceriaUpdateDTO
        {
            [Required(ErrorMessage = "Nombre is required.")]
            [StringLength(100, ErrorMessage = "Nombre cannot exceed 100 characters.")]
            public string Nombre { get; set; } = null!;

            [Required(ErrorMessage = "IdCategoriaProducto is required.")]
            public int IdCategoriaProducto { get; set; }

            [Url(ErrorMessage = "Imagen must be a valid URL if provided.")]
            public string? Imagen { get; set; }
        }

        // GET: api/ProductosDulceria
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductosDulceriaDTO>>> GetProductosDulceria()
        {
            var productos = await _context.ProductosDulceria
                .Include(pd => pd.IdCategoriaProductoNavigation)
                .Include(pd => pd.DetallesProductosTamanos)
                .ThenInclude(dpt => dpt.IdTamanoProductoNavigation)
                .Select(pd => new ProductosDulceriaDTO
                {
                    IdProducto = pd.IdProducto,
                    Nombre = pd.Nombre,
                    IdCategoriaProducto = pd.IdCategoriaProducto,
                    CategoriaNombre = pd.IdCategoriaProductoNavigation.Nombre,
                    Imagen = pd.Imagen,
                    DetallesProductosTamanos = pd.DetallesProductosTamanos.Select(dpt => new DetallesProductosTamanoDTO
                    {
                        IdDetalle = dpt.IdDetalle,
                        IdTamanoProducto = dpt.IdTamanoProducto,
                        TamanoNombre = dpt.IdTamanoProductoNavigation.Nombre,
                        Precio = dpt.Precio,
                        Stock = dpt.Stock
                    }).ToList()
                })
                .ToListAsync();

            return Ok(productos);
        }

        // GET: api/ProductosDulceria/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductosDulceriaDTO>> GetProductosDulcerium(int id)
        {
            var productosDulcerium = await _context.ProductosDulceria
                .Include(pd => pd.IdCategoriaProductoNavigation)
                .Include(pd => pd.DetallesProductosTamanos)
                .ThenInclude(dpt => dpt.IdTamanoProductoNavigation)
                .Select(pd => new ProductosDulceriaDTO
                {
                    IdProducto = pd.IdProducto,
                    Nombre = pd.Nombre,
                    IdCategoriaProducto = pd.IdCategoriaProducto,
                    CategoriaNombre = pd.IdCategoriaProductoNavigation.Nombre,
                    Imagen = pd.Imagen,
                    DetallesProductosTamanos = pd.DetallesProductosTamanos.Select(dpt => new DetallesProductosTamanoDTO
                    {
                        IdDetalle = dpt.IdDetalle,
                        IdTamanoProducto = dpt.IdTamanoProducto,
                        TamanoNombre = dpt.IdTamanoProductoNavigation.Nombre,
                        Precio = dpt.Precio,
                        Stock = dpt.Stock
                    }).ToList()
                })
                .FirstOrDefaultAsync(pd => pd.IdProducto == id);

            if (productosDulcerium == null)
            {
                return NotFound("Producto not found.");
            }

            return Ok(productosDulcerium);
        }

        // POST: api/ProductosDulceria
        [HttpPost]
        public async Task<ActionResult<ProductosDulceriaDTO>> PostProductosDulcerium(ProductosDulceriaCreateDTO createDTO)
        {
            // Validate Categoria exists
            if (!await _context.CategoriasProductos.AnyAsync(cp => cp.IdCategoriaProducto == createDTO.IdCategoriaProducto))
            {
                return BadRequest("Invalid IdCategoriaProducto.");
            }

            // Check for duplicate Nombre
            if (await _context.ProductosDulceria.AnyAsync(pd => pd.Nombre == createDTO.Nombre))
            {
                return Conflict("A product with this Nombre already exists.");
            }

            // Validate Imagen URL format if provided
            if (!string.IsNullOrWhiteSpace(createDTO.Imagen) && !IsValidUrl(createDTO.Imagen))
            {
                return BadRequest("Imagen must be a valid URL.");
            }

            var productosDulcerium = new ProductosDulcerium
            {
                Nombre = createDTO.Nombre,
                IdCategoriaProducto = createDTO.IdCategoriaProducto,
                Imagen = createDTO.Imagen
            };

            _context.ProductosDulceria.Add(productosDulcerium);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Database error: {ex.InnerException?.Message ?? ex.Message}");
            }

            var resultDTO = new ProductosDulceriaDTO
            {
                IdProducto = productosDulcerium.IdProducto,
                Nombre = productosDulcerium.Nombre,
                IdCategoriaProducto = productosDulcerium.IdCategoriaProducto,
                CategoriaNombre = (await _context.CategoriasProductos.FindAsync(productosDulcerium.IdCategoriaProducto))!.Nombre,
                Imagen = productosDulcerium.Imagen,
                DetallesProductosTamanos = new List<DetallesProductosTamanoDTO>()
            };

            return CreatedAtAction(nameof(GetProductosDulcerium), new { id = productosDulcerium.IdProducto }, resultDTO);
        }

        // PUT: api/ProductosDulceria/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProductosDulcerium(int id, ProductosDulceriaUpdateDTO updateDTO)
        {
            if (string.IsNullOrWhiteSpace(updateDTO.Nombre))
            {
                return BadRequest("Nombre is required.");
            }

            // Validate Categoria exists
            if (!await _context.CategoriasProductos.AnyAsync(cp => cp.IdCategoriaProducto == updateDTO.IdCategoriaProducto))
            {
                return BadRequest("Invalid IdCategoriaProducto.");
            }

            // Check for duplicate Nombre (excluding current product)
            if (await _context.ProductosDulceria.AnyAsync(pd => pd.Nombre == updateDTO.Nombre && pd.IdProducto != id))
            {
                return Conflict("A product with this Nombre already exists.");
            }

            // Validate Imagen URL format if provided
            if (!string.IsNullOrWhiteSpace(updateDTO.Imagen) && !IsValidUrl(updateDTO.Imagen))
            {
                return BadRequest("Imagen must be a valid URL.");
            }

            var existingProducto = await _context.ProductosDulceria.FindAsync(id);
            if (existingProducto == null)
            {
                return NotFound("Producto not found.");
            }

            // Update fields
            existingProducto.Nombre = updateDTO.Nombre;
            existingProducto.IdCategoriaProducto = updateDTO.IdCategoriaProducto;
            existingProducto.Imagen = updateDTO.Imagen;

            _context.Entry(existingProducto).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductosDulceriumExists(id))
                {
                    return NotFound("Producto not found.");
                }
                return StatusCode(StatusCodes.Status500InternalServerError, "Concurrency error occurred.");
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Database error: {ex.InnerException?.Message ?? ex.Message}");
            }

            return NoContent();
        }

        // DELETE: api/ProductosDulceria/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductosDulcerium(int id)
        {
            var productosDulcerium = await _context.ProductosDulceria.FindAsync(id);
            if (productosDulcerium == null)
            {
                return NotFound("Producto not found.");
            }

            // Check for dependent records in DetallesProductosTamanos
            if (await _context.DetallesProductosTamanos.AnyAsync(dpt => dpt.IdProducto == id))
            {
                return BadRequest("Cannot delete product with associated DetallesProductosTamanos.");
            }

            // Check for dependent records in ProductosPorCombos via DetallesProductosTamano
            if (await _context.ProductosPorCombos
                .Join(_context.DetallesProductosTamanos,
                    ppc => ppc.IdDetalleProductoTamano,
                    dpt => dpt.IdDetalle,
                    (ppc, dpt) => new { ppc, dpt })
                .AnyAsync(joined => joined.dpt.IdProducto == id))
            {
                return BadRequest("Cannot delete product with associated ProductosPorCombos.");
            }

            _context.ProductosDulceria.Remove(productosDulcerium);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Database error: {ex.InnerException?.Message ?? ex.Message}");
            }

            return NoContent();
        }

        private bool ProductosDulceriumExists(int id)
        {
            return _context.ProductosDulceria.Any(e => e.IdProducto == id);
        }

        private bool IsValidUrl(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return true; // Allow null or empty as it's optional

            // Simple URL validation regex
            string pattern = @"^(https?:\/\/)?([\da-z\.-]+)\.([a-z\.]{2,6})([\/\w \.-]*)*\/?$";
            return Regex.IsMatch(url, pattern, RegexOptions.IgnoreCase);
        }
    }
}