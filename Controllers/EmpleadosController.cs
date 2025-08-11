using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CinemaApi.Models;
using System.Text.Json.Serialization;

namespace CinemaApi.Controllers
{
    /// <summary>
    /// Controlador para gestionar empleados del cine
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class EmpleadosController : ControllerBase
    {
        private readonly TuDbContext _context;

        public EmpleadosController(TuDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene todos los empleados registrados
        /// </summary>
        /// <returns>Lista de empleados con información básica</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<EmpleadoListDto>>> GetEmpleados()
        {
            return await _context.Empleados
                .Include(e => e.IdPersonaNavigation)
                    .ThenInclude(p => p.Telefonos)
                .Select(e => new EmpleadoListDto
                {
                    IdEmpleado = e.IdEmpleado,
                    NombreCompleto = $"{e.IdPersonaNavigation.Pnombre} {e.IdPersonaNavigation.Papellido}",
                    Email = e.IdPersonaNavigation.Email,
                    Puesto = e.Puesto,
                    Salario = e.Salario,
                    FechaContratacion = e.FechaContratacion,
                    Telefonos = e.IdPersonaNavigation.Telefonos.Select(t => t.Numero).ToList()
                })
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene un empleado específico por ID
        /// </summary>
        /// <param name="id">ID del empleado</param>
        /// <returns>Información detallada del empleado</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EmpleadoDetailDto>> GetEmpleado(int id)
        {
            var empleado = await _context.Empleados
                .Include(e => e.IdPersonaNavigation)
                    .ThenInclude(p => p.Telefonos)
                .FirstOrDefaultAsync(e => e.IdEmpleado == id);

            if (empleado == null)
            {
                return NotFound(new { Message = $"Empleado con ID {id} no encontrado" });
            }

            var result = new EmpleadoDetailDto
            {
                IdEmpleado = empleado.IdEmpleado,
                Persona = new PersonaDto
                {
                    IdPersona = empleado.IdPersonaNavigation.IdPersona,
                    PrimerNombre = empleado.IdPersonaNavigation.Pnombre,
                    SegundoNombre = empleado.IdPersonaNavigation.Snombre,
                    PrimerApellido = empleado.IdPersonaNavigation.Papellido,
                    SegundoApellido = empleado.IdPersonaNavigation.Sapellido,
                    Email = empleado.IdPersonaNavigation.Email,
                    FechaNacimiento = empleado.IdPersonaNavigation.FechaNacimiento
                },
                Puesto = empleado.Puesto,
                Salario = empleado.Salario,
                FechaContratacion = empleado.FechaContratacion,
                Telefonos = empleado.IdPersonaNavigation.Telefonos.Select(t => new TelefonoDto
                {
                    IdTelefono = t.IdTelefono,
                    Numero = t.Numero
                }).ToList()
            };

            return Ok(result);
        }

        /// <summary>
        /// Actualiza un empleado existente
        /// </summary>
        /// <param name="id">ID del empleado</param>
        /// <param name="empleadoDto">Datos actualizados del empleado</param>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PutEmpleado(int id, EmpleadoUpdateDto empleadoDto)
        {
            if (id != empleadoDto.IdEmpleado)
            {
                return BadRequest(new { Message = "El ID en la URL no coincide con el ID del empleado" });
            }

            var empleado = await _context.Empleados.FindAsync(id);
            if (empleado == null)
            {
                return NotFound(new { Message = $"Empleado con ID {id} no encontrado" });
            }

            // Validar que la persona exista
            if (!await _context.Personas.AnyAsync(p => p.IdPersona == empleadoDto.IdPersona))
            {
                return BadRequest(new { Message = "La persona especificada no existe" });
            }

            // Validar puesto
            if (string.IsNullOrWhiteSpace(empleadoDto.Puesto))
            {
                return BadRequest(new { Message = "El puesto es obligatorio" });
            }

            // Validar salario
            if (empleadoDto.Salario.HasValue && empleadoDto.Salario <= 0)
            {
                return BadRequest(new { Message = "El salario debe ser mayor que cero" });
            }

            empleado.IdPersona = empleadoDto.IdPersona;
            empleado.Puesto = empleadoDto.Puesto;
            empleado.Salario = empleadoDto.Salario;
            empleado.FechaContratacion = empleadoDto.FechaContratacion;

            _context.Entry(empleado).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmpleadoExists(id))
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
        /// Registra un nuevo empleado
        /// </summary>
        /// <param name="empleadoDto">Datos del nuevo empleado</param>
        /// <returns>Empleado creado</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Empleado>> PostEmpleado(EmpleadoCreateDto empleadoDto)
        {
            // Validar campos requeridos de Persona
            if (string.IsNullOrWhiteSpace(empleadoDto.Pnombre) || string.IsNullOrWhiteSpace(empleadoDto.Papellido) ||
                string.IsNullOrWhiteSpace(empleadoDto.Snombre) || string.IsNullOrWhiteSpace(empleadoDto.Sapellido))
            {
                return BadRequest(new { Message = "Pnombre, Snombre, Papellido y Sapellido son obligatorios." });
            }

            // Validar formato de Email si se proporciona
            if (!string.IsNullOrWhiteSpace(empleadoDto.Email) && !IsValidEmail(empleadoDto.Email))
            {
                return BadRequest(new { Message = "Formato de Email inválido." });
            }

            // Validar FechaNacimiento si se proporciona
            if (empleadoDto.FechaNacimiento.HasValue && empleadoDto.FechaNacimiento > DateOnly.FromDateTime(DateTime.Today))
            {
                return BadRequest(new { Message = "FechaNacimiento no puede estar en el futuro." });
            }

            // Validar FechaContratacion
            if (empleadoDto.FechaContratacion > DateOnly.FromDateTime(DateTime.Today))
            {
                return BadRequest(new { Message = "FechaContratacion no puede estar en el futuro." });
            }

            // Validar Puesto
            if (string.IsNullOrWhiteSpace(empleadoDto.Puesto))
            {
                return BadRequest(new { Message = "El puesto es obligatorio." });
            }

            // Validar Salario
            if (empleadoDto.Salario.HasValue && empleadoDto.Salario <= 0)
            {
                return BadRequest(new { Message = "El salario debe ser mayor que cero." });
            }

            // Verificar si ya existe una Persona con el mismo Email
            if (!string.IsNullOrWhiteSpace(empleadoDto.Email) &&
                await _context.Personas.AnyAsync(p => p.Email == empleadoDto.Email))
            {
                return Conflict(new { Message = "Ya existe una persona con este Email." });
            }

            // Validar los números de teléfono si se proporcionan
            if (empleadoDto.Telefonos != null && empleadoDto.Telefonos.Any())
            {
                foreach (var numero in empleadoDto.Telefonos)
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
                    .Where(t => empleadoDto.Telefonos.Contains(t.Numero))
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
                    Pnombre = empleadoDto.Pnombre,
                    Snombre = empleadoDto.Snombre,
                    Papellido = empleadoDto.Papellido,
                    Sapellido = empleadoDto.Sapellido,
                    Email = empleadoDto.Email,
                    FechaNacimiento = empleadoDto.FechaNacimiento
                };
                _context.Personas.Add(persona);
                await _context.SaveChangesAsync();

                // Crear los Teléfonos asociados a la Persona
                if (empleadoDto.Telefonos != null && empleadoDto.Telefonos.Any())
                {
                    foreach (var numero in empleadoDto.Telefonos)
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

                // Crear el Empleado asociado a la Persona recién creada
                var empleado = new Empleado
                {
                    IdPersona = persona.IdPersona,
                    Puesto = empleadoDto.Puesto,
                    Salario = empleadoDto.Salario,
                    FechaContratacion = empleadoDto.FechaContratacion
                };

                // Validar que la persona no sea ya empleado
                if (await _context.Empleados.AnyAsync(e => e.IdPersona == persona.IdPersona))
                {
                    await transaction.RollbackAsync();
                    return BadRequest(new { Message = "Esta persona ya está registrada como empleado." });
                }

                _context.Empleados.Add(empleado);
                await _context.SaveChangesAsync();

                // Confirmar la transacción
                await transaction.CommitAsync();

                return CreatedAtAction("GetEmpleado", new { id = empleado.IdEmpleado }, empleado);
            }
            catch (DbUpdateException ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { Message = "Error al guardar los datos.", Error = ex.Message });
            }
        }

        /// <summary>
        /// Elimina un empleado
        /// </summary>
        /// <param name="id">ID del empleado a eliminar</param>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteEmpleado(int id)
        {
            var empleado = await _context.Empleados
                .Include(e => e.Facturas)
                .Include(e => e.EmpleadosDepartamentos)
                .FirstOrDefaultAsync(e => e.IdEmpleado == id);

            if (empleado == null)
            {
                return NotFound(new { Message = $"Empleado con ID {id} no encontrado" });
            }

            // Verificar si tiene facturas o departamentos asociados
            if (empleado.Facturas.Any())
            {
                return BadRequest(new { Message = "No se puede eliminar el empleado porque tiene facturas asociadas" });
            }
            if (empleado.EmpleadosDepartamentos.Any())
            {
                return BadRequest(new { Message = "No se puede eliminar el empleado porque está asignado a departamentos" });
            }

            _context.Empleados.Remove(empleado);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool EmpleadoExists(int id)
        {
            return _context.Empleados.Any(e => e.IdEmpleado == id);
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
    }

    // DTOs para Empleados
    public class EmpleadoListDto
    {
        /// <example>1</example>
        public int IdEmpleado { get; set; }
        /// <example>Juan Pérez</example>
        public string NombreCompleto { get; set; }
        /// <example>juan.perez@example.com</example>
        public string Email { get; set; }
        /// <example>Gerente</example>
        public string Puesto { get; set; }
        /// <example>50000.00</example>
        public decimal? Salario { get; set; }
        /// <example>2023-01-15</example>
        public DateOnly FechaContratacion { get; set; }
        /// <example>["555-1234567", "555-7654321"]</example>
        public List<string> Telefonos { get; set; }
    }

    public class EmpleadoDetailDto
    {
        /// <example>1</example>
        public int IdEmpleado { get; set; }
        public PersonaDto Persona { get; set; }
        /// <example>Gerente</example>
        public string Puesto { get; set; }
        /// <example>50000.00</example>
        public decimal? Salario { get; set; }
        /// <example>2023-01-15</example>
        public DateOnly FechaContratacion { get; set; }
        public List<TelefonoDto> Telefonos { get; set; }
    }

    public class EmpleadoCreateDto
    {
        /// <summary>
        /// Primer nombre de la persona que será empleado
        /// </summary>
        /// <example>Juan</example>
        [Required]
        public string Pnombre { get; set; }
        /// <example>Carlos</example>
        public string Snombre { get; set; }
        /// <example>Pérez</example>
        public string Papellido { get; set; }
        /// <example>Gómez</example>
        public string Sapellido { get; set; }
        /// <example>juan.perez@example.com</example>
        public string? Email { get; set; }
        /// <example>1985-05-15</example>
        public DateOnly? FechaNacimiento { get; set; }
        /// <example>Gerente</example>
        [Required]
        public string Puesto { get; set; }
        /// <example>50000.00</example>
        public decimal? Salario { get; set; }
        /// <example>2023-01-15</example>
        [Required]
        public DateOnly FechaContratacion { get; set; }
        public List<string> Telefonos { get; set; } = new List<string>();
    }

    public class EmpleadoUpdateDto
    {
        /// <example>1</example>
        [Required]
        public int IdEmpleado { get; set; }
        /// <example>1</example>
        [Required]
        public int IdPersona { get; set; }
        /// <example>Gerente</example>
        [Required]
        public string Puesto { get; set; }
        /// <example>50000.00</example>
        public decimal? Salario { get; set; }
        /// <example>2023-01-15</example>
        [Required]
        public DateOnly FechaContratacion { get; set; }
    }

}