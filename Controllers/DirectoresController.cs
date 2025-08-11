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
    /// Controlador para gestionar directores del cine
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class DirectoresController : ControllerBase
    {
        private readonly TuDbContext _context;

        public DirectoresController(TuDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene todos los directores registrados
        /// </summary>
        /// <returns>Lista de directores con información básica</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<DirectorListDto>>> GetDirectores()
        {
            return await _context.Directores
                .Include(d => d.IdPersonaNavigation)
                    .ThenInclude(p => p.Telefonos)
                .Select(d => new DirectorListDto
                {
                    IdDirector = d.IdDirector,
                    NombreCompleto = $"{d.IdPersonaNavigation.Pnombre} {d.IdPersonaNavigation.Papellido}",
                    Email = d.IdPersonaNavigation.Email,
                    Telefonos = d.IdPersonaNavigation.Telefonos.Select(t => t.Numero).ToList()
                })
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene un director específico por ID
        /// </summary>
        /// <param name="id">ID del director</param>
        /// <returns>Información detallada del director</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DirectorDetailDto>> GetDirector(int id)
        {
            var director = await _context.Directores
                .Include(d => d.IdPersonaNavigation)
                    .ThenInclude(p => p.Telefonos)
                .FirstOrDefaultAsync(d => d.IdDirector == id);

            if (director == null)
            {
                return NotFound(new { Message = $"Director con ID {id} no encontrado" });
            }

            var result = new DirectorDetailDto
            {
                IdDirector = director.IdDirector,
                Persona = new PersonaDto
                {
                    IdPersona = director.IdPersonaNavigation.IdPersona,
                    PrimerNombre = director.IdPersonaNavigation.Pnombre,
                    SegundoNombre = director.IdPersonaNavigation.Snombre,
                    PrimerApellido = director.IdPersonaNavigation.Papellido,
                    SegundoApellido = director.IdPersonaNavigation.Sapellido,
                    Email = director.IdPersonaNavigation.Email,
                    FechaNacimiento = director.IdPersonaNavigation.FechaNacimiento
                },
                Telefonos = director.IdPersonaNavigation.Telefonos.Select(t => new TelefonoDto
                {
                    IdTelefono = t.IdTelefono,
                    Numero = t.Numero
                }).ToList()
            };

            return Ok(result);
        }

        /// <summary>
        /// Actualiza un director existente
        /// </summary>
        /// <param name="id">ID del director</param>
        /// <param name="directorDto">Datos actualizados del director</param>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PutDirector(int id, DirectorUpdateDto directorDto)
        {
            if (id != directorDto.IdDirector)
            {
                return BadRequest(new { Message = "El ID en la URL no coincide con el ID del director" });
            }

            var director = await _context.Directores.FindAsync(id);
            if (director == null)
            {
                return NotFound();
            }

            // Validar que la persona exista
            if (!await _context.Personas.AnyAsync(p => p.IdPersona == directorDto.IdPersona))
            {
                return BadRequest(new { Message = "La persona especificada no existe" });
            }

            director.IdPersona = directorDto.IdPersona;
            _context.Entry(director).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DirectorExists(id))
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
        /// Registra un nuevo director
        /// </summary>
        /// <param name="directorDto">Datos del nuevo director</param>
        /// <returns>Director creado</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Directore>> PostDirector(DirectorCreateDto directorDto)
        {
            // Validar campos requeridos de Persona
            if (string.IsNullOrWhiteSpace(directorDto.Pnombre) || string.IsNullOrWhiteSpace(directorDto.Papellido))
            {
                return BadRequest(new { Message = "Pnombre y Papellido son obligatorios." });
            }

            // Validar formato de Email si se proporciona
            if (!string.IsNullOrWhiteSpace(directorDto.Email) && !IsValidEmail(directorDto.Email))
            {
                return BadRequest(new { Message = "Formato de Email inválido." });
            }

            // Validar FechaNacimiento si se proporciona
            if (directorDto.FechaNacimiento.HasValue && directorDto.FechaNacimiento > DateOnly.FromDateTime(DateTime.Today))
            {
                return BadRequest(new { Message = "FechaNacimiento no puede estar en el futuro." });
            }

            // Verificar si ya existe una Persona con el mismo Email
            if (!string.IsNullOrWhiteSpace(directorDto.Email) &&
                await _context.Personas.AnyAsync(p => p.Email == directorDto.Email))
            {
                return Conflict(new { Message = "Ya existe una persona con este Email." });
            }

            // Validar los números de teléfono si se proporcionan
            if (directorDto.Telefonos != null && directorDto.Telefonos.Any())
            {
                foreach (var numero in directorDto.Telefonos)
                {
                    if (string.IsNullOrWhiteSpace(numero))
                    {
                        return BadRequest(new { Message = "Uno o más números de teléfono están vacíos." });
                    }
                    if (!EsNumeroTelefonoValido(numero))
                    {
                        return BadRequest(new { Message = $"El número de teléfono '{numero}' no tiene un formato válido." });
                    }
                }
                // Verificar si algún número ya está registrado
                var telefonosExistentes = await _context.Telefonos
                    .Where(t => directorDto.Telefonos.Contains(t.Numero))
                    .Select(t => t.Numero)
                    .ToListAsync();
                if (telefonosExistentes.Any())
                {
                    return Conflict(new { Message = $"Los siguientes números ya están registrados: {string.Join(", ", telefonosExistentes)}." });
                }
            }

            // Iniciar una transacción para asegurar consistencia
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Crear la Persona
                var persona = new Persona
                {
                    Pnombre = directorDto.Pnombre,
                    Snombre = directorDto.Snombre,
                    Papellido = directorDto.Papellido,
                    Sapellido = directorDto.Sapellido,
                    Email = directorDto.Email,
                    FechaNacimiento = directorDto.FechaNacimiento
                };

                _context.Personas.Add(persona);
                await _context.SaveChangesAsync();

                // Crear los Teléfonos asociados a la Persona
                if (directorDto.Telefonos != null && directorDto.Telefonos.Any())
                {
                    foreach (var numero in directorDto.Telefonos)
                    {
                        var telefono = new Telefono
                        {
                            IdPersona = persona.IdPersona,
                            Numero = numero
                        };
                        _context.Telefonos.Add(telefono);
                    }
                    await _context.SaveChangesAsync();
                }

                // Crear el Director asociado a la Persona recién creada
                var director = new Directore
                {
                    IdPersona = persona.IdPersona
                };

                // Validar que la persona no sea ya director (por seguridad)
                if (await _context.Directores.AnyAsync(d => d.IdPersona == persona.IdPersona))
                {
                    await transaction.RollbackAsync();
                    return BadRequest(new { Message = "Esta persona ya está registrada como director." });
                }

                _context.Directores.Add(director);
                await _context.SaveChangesAsync();

                // Confirmar la transacción
                await transaction.CommitAsync();

                return CreatedAtAction("GetDirector", new { id = director.IdDirector }, director);
            }
            catch (DbUpdateException ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { Message = "Error al guardar los datos.", Error = ex.Message });
            }
        }

        /// <summary>
        /// Elimina un director
        /// </summary>
        /// <param name="id">ID del director a eliminar</param>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteDirector(int id)
        {
            var director = await _context.Directores
                .Include(d => d.Peliculas)
                .FirstOrDefaultAsync(d => d.IdDirector == id);

            if (director == null)
            {
                return NotFound(new { Message = $"Director con ID {id} no encontrado" });
            }

            // Verificar si tiene películas asociadas
            if (director.Peliculas.Any())
            {
                return BadRequest(new { Message = "No se puede eliminar el director porque tiene películas asociadas" });
            }

            _context.Directores.Remove(director);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Método auxiliar para validar Email
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        // Método auxiliar para validar número de teléfono
        private bool EsNumeroTelefonoValido(string numero)
        {
            return !string.IsNullOrWhiteSpace(numero) && numero.All(char.IsDigit) && numero.Length >= 8;
        }

        private bool DirectorExists(int id)
        {
            return _context.Directores.Any(e => e.IdDirector == id);
        }
    }

    // DTOs para Directores
    public class DirectorListDto
    {
        /// <example>1</example>
        public int IdDirector { get; set; }

        /// <example>Steven Spielberg</example>
        public string NombreCompleto { get; set; }

        /// <example>steven.spielberg@example.com</example>
        public string Email { get; set; }

        /// <example>["555-1234567", "555-7654321"]</example>
        public List<string> Telefonos { get; set; }
    }

    public class DirectorDetailDto
    {
        /// <example>1</example>
        public int IdDirector { get; set; }

        public PersonaDto Persona { get; set; }

        public List<TelefonoDto> Telefonos { get; set; }
    }

    public class DirectorCreateDto
    {
        /// <summary>
        /// Primer nombre del director
        /// </summary>
        /// <example>Steven</example>
        [Required]
        public string Pnombre { get; set; }

        /// <example>John</example>
        public string Snombre { get; set; }

        /// <summary>
        /// Primer apellido del director
        /// </summary>
        /// <example>Spielberg</example>
        [Required]
        public string Papellido { get; set; }

        /// <example>Smith</example>
        public string Sapellido { get; set; }

        /// <example>steven.spielberg@example.com</example>
        public string Email { get; set; }

        /// <example>1960-05-15</example>
        public DateOnly? FechaNacimiento { get; set; }

        /// <example>["555-1234567", "555-7654321"]</example>
        public List<string> Telefonos { get; set; } = new List<string>();
    }

    public class DirectorUpdateDto
    {
        /// <example>1</example>
        [Required]
        public int IdDirector { get; set; }

        /// <example>1</example>
        [Required]
        public int IdPersona { get; set; }
    }

}