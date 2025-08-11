using CinemaApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CinemaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalasController : ControllerBase
    {
        private readonly TuDbContext _context;

        public SalasController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/Salas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SalaDto>>> GetSalas()
        {
            var salas = await _context.Salas
                .Select(s => new SalaDto
                {
                    IdSala = s.IdSala,
                    NumeroSala = s.NumeroSala,
                    IdTipoSala = s.IdTipoSala,
                    TipoSalaNombre = s.IdTipoSalaNavigation.Nombre,
                    IdFormato = s.IdFormato,
                    FormatoNombre = s.IdFormatoNavigation.Nombre,
                    Capacidad = s.Capacidad
                })
                .ToListAsync();
            return Ok(salas);
        }

        // GET: api/Salas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SalaDto>> GetSala(int id)
        {
            var sala = await _context.Salas
                .Select(s => new SalaDto
                {
                    IdSala = s.IdSala,
                    NumeroSala = s.NumeroSala,
                    IdTipoSala = s.IdTipoSala,
                    TipoSalaNombre = s.IdTipoSalaNavigation.Nombre,
                    IdFormato = s.IdFormato,
                    FormatoNombre = s.IdFormatoNavigation.Nombre,
                    Capacidad = s.Capacidad
                })
                .FirstOrDefaultAsync(s => s.IdSala == id);

            if (sala == null)
            {
                return NotFound();
            }

            return Ok(sala);
        }

        // POST: api/Salas
        [HttpPost]
        public async Task<ActionResult<SalaDto>> PostSala(SalaDto salaDto)
        {
            if (string.IsNullOrWhiteSpace(salaDto.NumeroSala))
            {
                return BadRequest("NumeroSala is required.");
            }

            if (!await _context.TiposSalas.AnyAsync(ts => ts.IdTipoSala == salaDto.IdTipoSala))
            {
                return BadRequest("Invalid IdTipoSala.");
            }

            if (!await _context.FormatosPeliculas.AnyAsync(fp => fp.IdFormato == salaDto.IdFormato))
            {
                return BadRequest("Invalid IdFormato.");
            }

            if (salaDto.Capacidad <= 0)
            {
                return BadRequest("Capacidad must be greater than zero.");
            }

            if (await _context.Salas.AnyAsync(s => s.NumeroSala == salaDto.NumeroSala))
            {
                return Conflict("A Sala with this NumeroSala already exists.");
            }

            var sala = new Sala
            {
                NumeroSala = salaDto.NumeroSala,
                IdTipoSala = salaDto.IdTipoSala,
                IdFormato = salaDto.IdFormato,
                Capacidad = salaDto.Capacidad
            };

            _context.Salas.Add(sala);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (SalaExists(sala.IdSala))
                {
                    return Conflict();
                }
                throw;
            }

            salaDto.IdSala = sala.IdSala;
            salaDto.TipoSalaNombre = (await _context.TiposSalas.FindAsync(sala.IdTipoSala))?.Nombre;
            salaDto.FormatoNombre = (await _context.FormatosPeliculas.FindAsync(sala.IdFormato))?.Nombre;

            return CreatedAtAction(nameof(GetSala), new { id = sala.IdSala }, salaDto);
        }

        // PUT: api/Salas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSala(int id, SalaDto salaDto)
        {
            if (id != salaDto.IdSala)
            {
                return BadRequest("The provided ID does not match the Sala ID.");
            }

            if (string.IsNullOrWhiteSpace(salaDto.NumeroSala))
            {
                return BadRequest("NumeroSala is required.");
            }

            if (!await _context.TiposSalas.AnyAsync(ts => ts.IdTipoSala == salaDto.IdTipoSala))
            {
                return BadRequest("Invalid IdTipoSala.");
            }

            if (!await _context.FormatosPeliculas.AnyAsync(fp => fp.IdFormato == salaDto.IdFormato))
            {
                return BadRequest("Invalid IdFormato.");
            }

            if (salaDto.Capacidad <= 0)
            {
                return BadRequest("Capacidad must be greater than zero.");
            }

            if (await _context.Salas.AnyAsync(s => s.NumeroSala == salaDto.NumeroSala && s.IdSala != id))
            {
                return Conflict("A Sala with this NumeroSala already exists.");
            }

            var existingSala = await _context.Salas.FindAsync(id);
            if (existingSala == null)
            {
                return NotFound();
            }

            existingSala.NumeroSala = salaDto.NumeroSala;
            existingSala.IdTipoSala = salaDto.IdTipoSala;
            existingSala.IdFormato = salaDto.IdFormato;
            existingSala.Capacidad = salaDto.Capacidad;

            _context.Entry(existingSala).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SalaExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // DELETE: api/Salas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSala(int id)
        {
            var sala = await _context.Salas.FindAsync(id);
            if (sala == null)
            {
                return NotFound();
            }

            if (await _context.Butacas.AnyAsync(b => b.IdSala == id))
            {
                return BadRequest("Cannot delete Sala with associated Butacas.");
            }

            if (await _context.Carteleras.AnyAsync(c => c.IdSala == id))
            {
                return BadRequest("Cannot delete Sala with associated Carteleras.");
            }

            _context.Salas.Remove(sala);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool SalaExists(int id)
        {
            return _context.Salas.Any(e => e.IdSala == id);
        }
        [HttpGet("sala/{idSala}")]
        public async Task<ActionResult<IEnumerable<ButacaDto>>> GetButacasBySala(int idSala)
        {
            var butacas = await _context.Butacas
                .Where(b => b.IdSala == idSala)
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
    }


    public class SalaDto
    {
        public int IdSala { get; set; }
        public string NumeroSala { get; set; } = null!;
        public int IdTipoSala { get; set; }
        public string? TipoSalaNombre { get; set; }
        public int IdFormato { get; set; }
        public string? FormatoNombre { get; set; }
        public int Capacidad { get; set; }
    }
}