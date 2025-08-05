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
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class ButacasController : ControllerBase
    {
        private readonly TuDbContext _context;

        public ButacasController(TuDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene todas las butacas
        /// </summary>
        /// <returns>Lista de butacas con información básica</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ButacaResponseDto>>> GetButacas()
        {
            return await _context.Butacas
                .Include(b => b.IdSalaNavigation)
                .Include(b => b.IdTipoButacaNavigation)
                .Select(b => new ButacaResponseDto
                {
                    IdButaca = b.IdButaca,
                    Sala = $"Sala {b.IdSalaNavigation.NumeroSala}",
                    Fila = b.Fila,
                    NumeroButaca = b.NumeroButaca,
                    TipoButaca = b.IdTipoButacaNavigation.Nombre,
                    PrecioAdicional = b.IdTipoButacaNavigation.PrecioAdicional,
                    Disponible = b.Disponible,
                    TipoSala = b.IdSalaNavigation.IdTipoSalaNavigation.Nombre,
                    Formato = b.IdSalaNavigation.IdFormatoNavigation.Nombre
                })
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene una butaca específica por ID
        /// </summary>
        /// <param name="id">ID de la butaca</param>
        /// <returns>Información detallada de la butaca</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ButacaDetailDto>> GetButaca(int id)
        {
            var butaca = await _context.Butacas
                .Include(b => b.IdSalaNavigation)
                    .ThenInclude(s => s.IdTipoSalaNavigation)
                .Include(b => b.IdSalaNavigation)
                    .ThenInclude(s => s.IdFormatoNavigation)
                .Include(b => b.IdTipoButacaNavigation)
                .FirstOrDefaultAsync(b => b.IdButaca == id);

            if (butaca == null)
            {
                return NotFound(new { Message = $"No se encontró la butaca con ID {id}" });
            }

            var result = new ButacaDetailDto
            {
                IdButaca = butaca.IdButaca,
                Sala = new SalaDto
                {
                    IdSala = butaca.IdSalaNavigation.IdSala,
                    NumeroSala = butaca.IdSalaNavigation.NumeroSala,
                    TipoSala = butaca.IdSalaNavigation.IdTipoSalaNavigation.Nombre,
                    Formato = butaca.IdSalaNavigation.IdFormatoNavigation.Nombre,
                    Capacidad = butaca.IdSalaNavigation.Capacidad
                },
                Fila = butaca.Fila,
                NumeroButaca = butaca.NumeroButaca,
                TipoButaca = new TipoButacaDto
                {
                    IdTipoButaca = butaca.IdTipoButacaNavigation.IdTipoButaca,
                    Nombre = butaca.IdTipoButacaNavigation.Nombre,
                    PrecioAdicional = butaca.IdTipoButacaNavigation.PrecioAdicional
                },
                Disponible = butaca.Disponible
            };

            return Ok(result);
        }

        /// <summary>
        /// Actualiza una butaca existente
        /// </summary>
        /// <param name="id">ID de la butaca a actualizar</param>
        /// <param name="butacaDto">Datos actualizados de la butaca</param>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PutButaca(int id, ButacaUpdateDto butacaDto)
        {
            if (id != butacaDto.IdButaca)
            {
                return BadRequest(new { Message = "El ID en la URL no coincide con el ID de la butaca" });
            }

            var butaca = await _context.Butacas.FindAsync(id);
            if (butaca == null)
            {
                return NotFound();
            }

            // Validar que la sala existe
            if (!await _context.Salas.AnyAsync(s => s.IdSala == butacaDto.IdSala))
            {
                return BadRequest(new { Message = "La sala especificada no existe" });
            }

            // Validar que el tipo de butaca existe
            if (!await _context.TiposButacas.AnyAsync(t => t.IdTipoButaca == butacaDto.IdTipoButaca))
            {
                return BadRequest(new { Message = "El tipo de butaca especificado no existe" });
            }

            butaca.IdSala = butacaDto.IdSala;
            butaca.Fila = butacaDto.Fila;
            butaca.NumeroButaca = butacaDto.NumeroButaca;
            butaca.IdTipoButaca = butacaDto.IdTipoButaca;
            butaca.Disponible = butacaDto.Disponible;

            _context.Entry(butaca).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ButacaExists(id))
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
        /// Crea una nueva butaca
        /// </summary>
        /// <param name="butacaDto">Datos de la nueva butaca</param>
        /// <returns>Butaca creada</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Butaca>> PostButaca(ButacaCreateDto butacaDto)
        {
            // Validar que la sala existe
            if (!await _context.Salas.AnyAsync(s => s.IdSala == butacaDto.IdSala))
            {
                return BadRequest(new { Message = "La sala especificada no existe" });
            }

            // Validar que el tipo de butaca existe
            if (!await _context.TiposButacas.AnyAsync(t => t.IdTipoButaca == butacaDto.IdTipoButaca))
            {
                return BadRequest(new { Message = "El tipo de butaca especificado no existe" });
            }

            // Validar que no exista ya una butaca con la misma fila/número en la misma sala
            if (await _context.Butacas.AnyAsync(b =>
                b.IdSala == butacaDto.IdSala &&
                b.Fila == butacaDto.Fila &&
                b.NumeroButaca == butacaDto.NumeroButaca))
            {
                return BadRequest(new { Message = "Ya existe una butaca con esa fila y número en esta sala" });
            }

            var butaca = new Butaca
            {
                IdSala = butacaDto.IdSala,
                Fila = butacaDto.Fila,
                NumeroButaca = butacaDto.NumeroButaca,
                IdTipoButaca = butacaDto.IdTipoButaca,
                Disponible = butacaDto.Disponible
            };

            _context.Butacas.Add(butaca);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetButaca", new { id = butaca.IdButaca }, butaca);
        }

        /// <summary>
        /// Elimina una butaca
        /// </summary>
        /// <param name="id">ID de la butaca a eliminar</param>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteButaca(int id)
        {
            var butaca = await _context.Butacas
                .Include(b => b.Boletos)
                .FirstOrDefaultAsync(b => b.IdButaca == id);

            if (butaca == null)
            {
                return NotFound(new { Message = $"No se encontró la butaca con ID {id}" });
            }

            // Verificar si tiene boletos asociados
            if (butaca.Boletos.Any())
            {
                return BadRequest(new { Message = "No se puede eliminar la butaca porque tiene boletos asociados" });
            }

            _context.Butacas.Remove(butaca);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ButacaExists(int id)
        {
            return _context.Butacas.Any(e => e.IdButaca == id);
        }
    }

    // DTOs para Butacas
    public class ButacaCreateDto
    {
        /// <example>1</example>
        [Required]
        public int IdSala { get; set; }

        /// <example>A</example>
        [Required]
        [StringLength(1, MinimumLength = 1)]
        public string Fila { get; set; }

        /// <example>5</example>
        [Required]
        [Range(1, 100)]
        public int NumeroButaca { get; set; }

        /// <example>1</example>
        [Required]
        public int IdTipoButaca { get; set; }

        /// <example>true</example>
        public bool Disponible { get; set; } = true;
    }

    public class ButacaUpdateDto
    {
        /// <example>1</example>
        [Required]
        public int IdButaca { get; set; }

        /// <example>1</example>
        [Required]
        public int IdSala { get; set; }

        /// <example>B</example>
        [Required]
        [StringLength(1, MinimumLength = 1)]
        public string Fila { get; set; }

        /// <example>7</example>
        [Required]
        [Range(1, 100)]
        public int NumeroButaca { get; set; }

        /// <example>2</example>
        [Required]
        public int IdTipoButaca { get; set; }

        /// <example>true</example>
        public bool Disponible { get; set; }
    }

    public class ButacaResponseDto
    {
        /// <example>1</example>
        public int IdButaca { get; set; }

        /// <example>Sala 1</example>
        public string Sala { get; set; }

        /// <example>A</example>
        public string Fila { get; set; }

        /// <example>5</example>
        public int NumeroButaca { get; set; }

        /// <example>VIP</example>
        public string TipoButaca { get; set; }

        /// <example>2.50</example>
        public decimal PrecioAdicional { get; set; }

        /// <example>true</example>
        public bool Disponible { get; set; }

        /// <example>3D</example>
        public string TipoSala { get; set; }

        /// <example>IMAX</example>
        public string Formato { get; set; }
    }

    public class ButacaDetailDto
    {
        /// <example>1</example>
        public int IdButaca { get; set; }

        public SalaDto Sala { get; set; }

        /// <example>A</example>
        public string Fila { get; set; }

        /// <example>5</example>
        public int NumeroButaca { get; set; }

        public TipoButacaDto TipoButaca { get; set; }

        /// <example>true</example>
        public bool Disponible { get; set; }
    }

    public class SalaDto
    {
        /// <example>1</example>
        public int IdSala { get; set; }

        /// <example>1</example>
        public string NumeroSala { get; set; }

        /// <example>3D</example>
        public string TipoSala { get; set; }

        /// <example>IMAX</example>
        public string Formato { get; set; }

        /// <example>120</example>
        public int Capacidad { get; set; }
    }

    public class TipoButacaDto
    {
        /// <example>1</example>
        public int IdTipoButaca { get; set; }

        /// <example>VIP</example>
        public string Nombre { get; set; }

        /// <example>2.50</example>
        public decimal PrecioAdicional { get; set; }
    }
}