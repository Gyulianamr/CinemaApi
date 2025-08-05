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
    public class FuncionesController : ControllerBase
    {
        private readonly TuDbContext _context;

        public FuncionesController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/Funciones
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Funcione>>> GetFunciones()
        {
            return await _context.Funciones.ToListAsync();
        }

        // GET: api/Funciones/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Funcione>> GetFuncione(int id)
        {
            var funcione = await _context.Funciones.FindAsync(id);

            if (funcione == null)
            {
                return NotFound();
            }

            return funcione;
        }
        [HttpGet("{idFuncion}/butacas-disponibles")]
        public async Task<ActionResult<IEnumerable<ButacaDisponibleResponse>>> GetButacasDisponibles(int idFuncion)
        {
            try
            {
                // 1. Verificar que la función exista y cargar relaciones necesarias
                var funcion = await _context.Funciones
                    .Include(f => f.IdCarteleraNavigation)
                        .ThenInclude(c => c.IdSalaNavigation)
                            .ThenInclude(s => s.Butacas)
                    .FirstOrDefaultAsync(f => f.IdFuncion == idFuncion);

                if (funcion == null)
                {
                    return NotFound(new { Message = $"No se encontró la función con ID {idFuncion}" });
                }

                // 2. Obtener IDs de butacas ocupadas para esta función
                var butacasOcupadasIds = await _context.Boletos
                    .Where(b => b.IdFuncion == idFuncion && b.EstadoBoleto == "Activo")
                    .Select(b => b.IdButaca)
                    .ToListAsync();

                // 3. Preparar respuesta con butacas disponibles
                var butacasDisponibles = funcion.IdCarteleraNavigation.IdSalaNavigation.Butacas
                    .Where(b => !butacasOcupadasIds.Contains(b.IdButaca))
                    .Select(b => new ButacaDisponibleResponse
                    {
                        IdButaca = b.IdButaca,
                        Fila = b.Fila,
                        NumeroButaca = b.NumeroButaca,
                        Disponible = true,
                        PrecioFuncion = funcion.Precio
                        // Eliminado TipoSala ya que no existe en el modelo
                    })
                    .OrderBy(b => b.Fila)
                    .ThenBy(b => b.NumeroButaca)
                    .ToList();

                return Ok(butacasDisponibles);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "Ocurrió un error al procesar la solicitud",
                    Detail = ex.Message
                });
            }
        }
    

    public class ButacaDisponibleResponse
    {
        public int IdButaca { get; set; }
        public string Fila { get; set; }
        public int NumeroButaca { get; set; }
        public bool Disponible { get; set; }
        public decimal PrecioFuncion { get; set; }
        // Eliminado TipoSala de la respuesta
    }



// PUT: api/Funciones/5
// To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
[HttpPut("{id}")]
public async Task<IActionResult> PutFuncione(int id, Funcione funcione)
        {
            if (id != funcione.IdFuncion)
            {
                return BadRequest();
            }

            _context.Entry(funcione).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FuncioneExists(id))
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

        // POST: api/Funciones
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Funcione>> PostFuncione(Funcione funcione)
        {
            _context.Funciones.Add(funcione);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetFuncione", new { id = funcione.IdFuncion }, funcione);
        }

        // DELETE: api/Funciones/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFuncione(int id)
        {
            var funcione = await _context.Funciones.FindAsync(id);
            if (funcione == null)
            {
                return NotFound();
            }

            _context.Funciones.Remove(funcione);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool FuncioneExists(int id)
        {
            return _context.Funciones.Any(e => e.IdFuncion == id);
        }
    }
}
