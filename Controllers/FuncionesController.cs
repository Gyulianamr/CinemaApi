using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CinemaApi.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CinemaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FuncionesController : ControllerBase
    {
        private readonly TuDbContext _context;
        private readonly JsonSerializerOptions _jsonOptions;

        public FuncionesController(TuDbContext context)
        {
            _context = context;
            _jsonOptions = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.Preserve,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                Converters = { new DateOnlyJsonConverter(), new TimeOnlyJsonConverter() }
            };
        }

        // GET: api/Funciones
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FuncionDto>>> GetFunciones()
        {
            try
            {
                var funciones = await _context.Funciones
                    .AsNoTracking()
                    .Include(f => f.IdCarteleraNavigation)
                        .ThenInclude(c => c.IdPeliculaNavigation)
                    .Include(f => f.IdIdiomaNavigation)
                    .Include(f => f.HorariosFunciones)
                    .ToListAsync();

                return Ok(funciones.Select(f => MapToDto(f)));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = "Error al obtener las funciones",
                    Error = ex.Message,
                    InnerError = ex.InnerException?.Message
                });
            }
        }

        // GET: api/Funciones/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FuncionDto>> GetFuncione(int id)
        {
            try
            {
                var funcione = await _context.Funciones
                    .AsNoTracking()
                    .Include(f => f.IdCarteleraNavigation)
                        .ThenInclude(c => c.IdPeliculaNavigation)
                    .Include(f => f.IdIdiomaNavigation)
                    .Include(f => f.HorariosFunciones)
                    .FirstOrDefaultAsync(f => f.IdFuncion == id);

                if (funcione == null)
                {
                    return NotFound(new { Message = $"No se encontró la función con ID {id}" });
                }

                return Ok(MapToDto(funcione));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = $"Error al obtener la función con ID {id}",
                    Error = ex.Message,
                    InnerError = ex.InnerException?.Message
                });
            }
        }

        [HttpGet("{id}/horarios")]
        public async Task<ActionResult<IEnumerable<HorarioFuncionDto>>> GetHorariosFuncion(int id)
        {
            var horarios = await _context.HorariosFunciones
                .Where(h => h.IdFuncion == id)
                .Select(h => new HorarioFuncionDto
                {
                    IdHorarioFuncion = h.IdHorarioFuncion,
                    Fecha = h.Fecha,
                    HoraInicio = h.HoraInicio,
                    HoraFin = h.HoraFin
                })
                .ToListAsync();

            if (!horarios.Any())
            {
                return NotFound(new { Message = $"No se encontraron horarios para la función con ID {id}" });
            }

            return horarios;
        }

        // PUT: api/Funciones/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFuncione(int id, FuncionUpdateDto funcioneDto)
        {
            if (id != funcioneDto.IdFuncion)
            {
                return BadRequest();
            }

            var funcionExistente = await _context.Funciones
                .Include(f => f.HorariosFunciones)
                .FirstOrDefaultAsync(f => f.IdFuncion == id);

            if (funcionExistente == null)
            {
                return NotFound();
            }

            // Actualizar propiedades básicas
            funcionExistente.Precio = funcioneDto.Precio;
            funcionExistente.IdIdioma = funcioneDto.IdIdioma;

            // Actualizar horarios
            await ActualizarHorariosFuncion(funcionExistente, funcioneDto.Horarios);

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
        [HttpPost]
        public async Task<ActionResult<FuncionDto>> PostFuncione(FuncionCreateDto funcioneDto)
        {
            // Validar que la cartelera exista
            var cartelera = await _context.Carteleras.FindAsync(funcioneDto.IdCartelera);
            if (cartelera == null)
            {
                return BadRequest(new { Message = "La cartelera especificada no existe" });
            }

            // Validar que el idioma exista
            var idioma = await _context.Idiomas.FindAsync(funcioneDto.IdIdioma);
            if (idioma == null)
            {
                return BadRequest(new { Message = "El idioma especificado no existe" });
            }

            var funcione = new Funcione
            {
                IdCartelera = funcioneDto.IdCartelera,
                Precio = funcioneDto.Precio,
                IdIdioma = funcioneDto.IdIdioma,
                HorariosFunciones = funcioneDto.Horarios.Select(h => new HorariosFuncione
                {
                    Fecha = h.Fecha,
                    HoraInicio = h.HoraInicio,
                    HoraFin = h.HoraFin
                }).ToList()
            };

            _context.Funciones.Add(funcione);
            await _context.SaveChangesAsync();

            var funcionCreada = await _context.Funciones
                .Include(f => f.IdCarteleraNavigation)
                    .ThenInclude(c => c.IdPeliculaNavigation)
                .Include(f => f.IdIdiomaNavigation)
                .Include(f => f.HorariosFunciones)
                .FirstOrDefaultAsync(f => f.IdFuncion == funcione.IdFuncion);

            return CreatedAtAction("GetFuncione", new { id = funcione.IdFuncion }, MapToDto(funcionCreada));
        }

        // DELETE: api/Funciones/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFuncione(int id)
        {
            var funcione = await _context.Funciones
                .Include(f => f.HorariosFunciones)
                .Include(f => f.Boletos)
                .FirstOrDefaultAsync(f => f.IdFuncion == id);

            if (funcione == null)
            {
                return NotFound();
            }

            // Verificar si hay boletos asociados
            if (funcione.Boletos.Any())
            {
                return BadRequest(new { Message = "No se puede eliminar la función porque tiene boletos asociados" });
            }

            // Eliminar horarios primero
            _context.HorariosFunciones.RemoveRange(funcione.HorariosFunciones);

            // Luego eliminar la función
            _context.Funciones.Remove(funcione);
            await _context.SaveChangesAsync();

            return NoContent();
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

        private bool FuncioneExists(int id)
        {
            return _context.Funciones.Any(e => e.IdFuncion == id);
        }

        private async Task ActualizarHorariosFuncion(Funcione funcion, List<HorarioFuncionDto> horariosDtos)
        {
            // Eliminar horarios que no están en la lista nueva
            var horariosAEliminar = funcion.HorariosFunciones
                .Where(h => !horariosDtos.Any(hd => hd.IdHorarioFuncion == h.IdHorarioFuncion))
                .ToList();

            foreach (var horario in horariosAEliminar)
            {
                _context.HorariosFunciones.Remove(horario);
            }

            // Actualizar horarios existentes y agregar nuevos
            foreach (var horarioDto in horariosDtos)
            {
                if (horarioDto.IdHorarioFuncion == 0)
                {
                    // Nuevo horario
                    funcion.HorariosFunciones.Add(new HorariosFuncione
                    {
                        Fecha = horarioDto.Fecha,
                        HoraInicio = horarioDto.HoraInicio,
                        HoraFin = horarioDto.HoraFin
                    });
                }
                else
                {
                    // Horario existente
                    var horarioExistente = funcion.HorariosFunciones
                        .FirstOrDefault(h => h.IdHorarioFuncion == horarioDto.IdHorarioFuncion);

                    if (horarioExistente != null)
                    {
                        horarioExistente.Fecha = horarioDto.Fecha;
                        horarioExistente.HoraInicio = horarioDto.HoraInicio;
                        horarioExistente.HoraFin = horarioDto.HoraFin;
                    }
                }
            }
        }

        private FuncionDto MapToDto(Funcione funcione)
        {
            if (funcione == null) return null;

            return new FuncionDto
            {
                IdFuncion = funcione.IdFuncion,
                IdCartelera = funcione.IdCartelera,
                Pelicula = funcione.IdCarteleraNavigation?.IdPeliculaNavigation?.Titulo ?? "Desconocida",
                Precio = funcione.Precio,
                Idioma = funcione.IdIdiomaNavigation?.Nombre ?? "Desconocido",
                Horarios = funcione.HorariosFunciones?.Select(h => new HorarioFuncionDto
                {
                    IdHorarioFuncion = h.IdHorarioFuncion,
                    Fecha = h.Fecha,
                    HoraInicio = h.HoraInicio,
                    HoraFin = h.HoraFin
                }).ToList() ?? new List<HorarioFuncionDto>()
            };
        }
    }

    // Converters para DateOnly y TimeOnly
    public class DateOnlyJsonConverter : JsonConverter<DateOnly>
    {
        private const string Format = "yyyy-MM-dd";

        public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return DateOnly.Parse(reader.GetString());
        }

        public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString(Format));
        }
    }

    public class TimeOnlyJsonConverter : JsonConverter<TimeOnly>
    {
        private const string Format = "HH:mm:ss";

        public override TimeOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return TimeOnly.Parse(reader.GetString());
        }

        public override void Write(Utf8JsonWriter writer, TimeOnly value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString(Format));
        }
    }

    // DTOs para las solicitudes y respuestas
    public class FuncionDto
    {
        public int IdFuncion { get; set; }
        public int IdCartelera { get; set; }
        public string Pelicula { get; set; }
        public decimal Precio { get; set; }
        public string Idioma { get; set; }
        public List<HorarioFuncionDto> Horarios { get; set; }
    }

    public class FuncionCreateDto
    {
        public int IdCartelera { get; set; }
        public decimal Precio { get; set; }
        public int IdIdioma { get; set; }
        public List<HorarioFuncionCreateDto> Horarios { get; set; }
    }

    public class FuncionUpdateDto
    {
        public int IdFuncion { get; set; }
        public decimal Precio { get; set; }
        public int IdIdioma { get; set; }
        public List<HorarioFuncionDto> Horarios { get; set; }
    }

    public class HorarioFuncionDto
    {
        public int IdHorarioFuncion { get; set; }
        public DateOnly Fecha { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
    }

    public class HorarioFuncionCreateDto
    {
        public DateOnly Fecha { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
    }

    public class ButacaDisponibleResponse
    {
        public int IdButaca { get; set; }
        public string Fila { get; set; }
        public int NumeroButaca { get; set; }
        public bool Disponible { get; set; }
        public decimal PrecioFuncion { get; set; }
    }
}