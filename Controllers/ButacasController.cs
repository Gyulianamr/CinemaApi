using CinemaApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CinemaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ButacasController : ControllerBase
    {
        private readonly TuDbContext _context;

        public ButacasController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/Butacas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ButacaDto>>> GetButacas()
        {
            var butacas = await _context.Butacas
                .Select(b => new ButacaDto
                {
                    IdButaca = b.IdButaca,
                    IdSala = b.IdSala,
                    SalaNumero = b.IdSalaNavigation.NumeroSala,
                    Fila = b.Fila,
                    NumeroButaca = b.NumeroButaca,
                    IdTipoButaca = b.IdTipoButaca,
                    TipoButacaNombre = b.IdTipoButacaNavigation.Nombre,
                    PrecioAdicional = b.IdTipoButacaNavigation.PrecioAdicional,
                    Disponible = b.Disponible
                })
                .ToListAsync();
            return Ok(butacas);
        }

        // GET: api/Butacas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ButacaDto>> GetButaca(int id)
        {
            var butaca = await _context.Butacas
                .Select(b => new ButacaDto
                {
                    IdButaca = b.IdButaca,
                    IdSala = b.IdSala,
                    SalaNumero = b.IdSalaNavigation.NumeroSala,
                    Fila = b.Fila,
                    NumeroButaca = b.NumeroButaca,
                    IdTipoButaca = b.IdTipoButaca,
                    TipoButacaNombre = b.IdTipoButacaNavigation.Nombre,
                    PrecioAdicional = b.IdTipoButacaNavigation.PrecioAdicional,
                    Disponible = b.Disponible
                })
                .FirstOrDefaultAsync(b => b.IdButaca == id);

            if (butaca == null)
            {
                return NotFound();
            }

            return Ok(butaca);
        }

        // POST: api/Butacas
        [HttpPost]
        public async Task<ActionResult<ButacaDto>> PostButaca(ButacaDto butacaDto)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(butacaDto.Fila))
            {
                return BadRequest("Fila is required.");
            }

            if (butacaDto.NumeroButaca <= 0)
            {
                return BadRequest("NumeroButaca must be greater than zero.");
            }

            // Validate related entities
            if (!await _context.Salas.AnyAsync(s => s.IdSala == butacaDto.IdSala))
            {
                return BadRequest("Invalid IdSala.");
            }

            if (!await _context.TiposButacas.AnyAsync(tb => tb.IdTipoButaca == butacaDto.IdTipoButaca))
            {
                return BadRequest("Invalid IdTipoButaca.");
            }

            // Check for duplicate Fila and NumeroButaca in the same Sala
            if (await _context.Butacas.AnyAsync(b => b.IdSala == butacaDto.IdSala && b.Fila == butacaDto.Fila && b.NumeroButaca == butacaDto.NumeroButaca))
            {
                return Conflict("A Butaca with this Fila and NumeroButaca already exists in this Sala.");
            }

            // Map DTO to Butaca
            var butaca = new Butaca
            {
                IdSala = butacaDto.IdSala,
                Fila = butacaDto.Fila,
                NumeroButaca = butacaDto.NumeroButaca,
                IdTipoButaca = butacaDto.IdTipoButaca,
                Disponible = butacaDto.Disponible
            };

            _context.Butacas.Add(butaca);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (ButacaExists(butaca.IdButaca))
                {
                    return Conflict();
                }
                throw;
            }

            // Map back to DTO for response
            butacaDto.IdButaca = butaca.IdButaca;
            butacaDto.SalaNumero = (await _context.Salas.FindAsync(butaca.IdSala))?.NumeroSala;
            butacaDto.TipoButacaNombre = (await _context.TiposButacas.FindAsync(butaca.IdTipoButaca))?.Nombre;
            butacaDto.PrecioAdicional = (await _context.TiposButacas.FindAsync(butaca.IdTipoButaca))?.PrecioAdicional ?? 0;

            return CreatedAtAction(nameof(GetButaca), new { id = butaca.IdButaca }, butacaDto);
        }

        // PUT: api/Butacas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutButaca(int id, ButacaDto butacaDto)
        {
            if (id != butacaDto.IdButaca)
            {
                return BadRequest("The provided ID does not match the Butaca ID.");
            }

            // Validate required fields
            if (string.IsNullOrWhiteSpace(butacaDto.Fila))
            {
                return BadRequest("Fila is required.");
            }

            if (butacaDto.NumeroButaca <= 0)
            {
                return BadRequest("NumeroButaca must be greater than zero.");
            }

            // Validate related entities
            if (!await _context.Salas.AnyAsync(s => s.IdSala == butacaDto.IdSala))
            {
                return BadRequest("Invalid IdSala.");
            }

            if (!await _context.TiposButacas.AnyAsync(tb => tb.IdTipoButaca == butacaDto.IdTipoButaca))
            {
                return BadRequest("Invalid IdTipoButaca.");
            }

            // Check for duplicate Fila and NumeroButaca in the same Sala (excluding current Butaca)
            if (await _context.Butacas.AnyAsync(b => b.IdSala == butacaDto.IdSala && b.Fila == butacaDto.Fila && b.NumeroButaca == butacaDto.NumeroButaca && b.IdButaca != id))
            {
                return Conflict("A Butaca with this Fila and NumeroButaca already exists in this Sala.");
            }

            var existingButaca = await _context.Butacas.FindAsync(id);
            if (existingButaca == null)
            {
                return NotFound();
            }

            // Update Butaca
            existingButaca.IdSala = butacaDto.IdSala;
            existingButaca.Fila = butacaDto.Fila;
            existingButaca.NumeroButaca = butacaDto.NumeroButaca;
            existingButaca.IdTipoButaca = butacaDto.IdTipoButaca;
            existingButaca.Disponible = butacaDto.Disponible;

            _context.Entry(existingButaca).State = EntityState.Modified;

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
                throw;
            }

            return NoContent();
        }

        // DELETE: api/Butacas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteButaca(int id)
        {
            var butaca = await _context.Butacas.FindAsync(id);
            if (butaca == null)
            {
                return NotFound();
            }

            // Check for dependent records
            if (await _context.Boletos.AnyAsync(b => b.IdButaca == id))
            {
                return BadRequest("Cannot delete Butaca with associated Boletos.");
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

    public class ButacaDto
    {
        public int IdButaca { get; set; }
        public int IdSala { get; set; }
        public string? SalaNumero { get; set; }
        public string Fila { get; set; } = null!;
        public int NumeroButaca { get; set; }
        public int IdTipoButaca { get; set; }
        public string? TipoButacaNombre { get; set; }
        public decimal PrecioAdicional { get; set; }
        public bool Disponible { get; set; }
    }
}