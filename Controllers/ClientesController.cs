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
    /// Controlador para gestionar clientes del cine
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class ClientesController : ControllerBase
    {
        private readonly TuDbContext _context;

        public ClientesController(TuDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene todos los clientes registrados
        /// </summary>
        /// <returns>Lista de clientes con información básica</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ClienteListDto>>> GetClientes()
        {
            return await _context.Clientes
                .Include(c => c.IdPersonaNavigation)
                    .ThenInclude(p => p.Telefonos)
                .Select(c => new ClienteListDto
                {
                    IdCliente = c.IdCliente,
                    NombreCompleto = $"{c.IdPersonaNavigation.Pnombre} {c.IdPersonaNavigation.Papellido}",
                    Email = c.IdPersonaNavigation.Email,
                    FechaRegistro = c.FechaRegistro,
                    Telefonos = c.IdPersonaNavigation.Telefonos.Select(t => t.Numero).ToList()
                })
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene un cliente específico por ID
        /// </summary>
        /// <param name="id">ID del cliente</param>
        /// <returns>Información detallada del cliente</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClienteDetailDto>> GetCliente(int id)
        {
            var cliente = await _context.Clientes
                .Include(c => c.IdPersonaNavigation)
                    .ThenInclude(p => p.Telefonos)
                .FirstOrDefaultAsync(c => c.IdCliente == id);

            if (cliente == null)
            {
                return NotFound(new { Message = $"Cliente con ID {id} no encontrado" });
            }

            var result = new ClienteDetailDto
            {
                IdCliente = cliente.IdCliente,
                Persona = new PersonaDto
                {
                    IdPersona = cliente.IdPersonaNavigation.IdPersona,
                    PrimerNombre = cliente.IdPersonaNavigation.Pnombre,
                    SegundoNombre = cliente.IdPersonaNavigation.Snombre,
                    PrimerApellido = cliente.IdPersonaNavigation.Papellido,
                    SegundoApellido = cliente.IdPersonaNavigation.Sapellido,
                    Email = cliente.IdPersonaNavigation.Email,
                    FechaNacimiento = cliente.IdPersonaNavigation.FechaNacimiento
                },
                FechaRegistro = cliente.FechaRegistro,
                Telefonos = cliente.IdPersonaNavigation.Telefonos.Select(t => new TelefonoDto
                {
                    IdTelefono = t.IdTelefono,
                    Numero = t.Numero
                }).ToList()
            };

            return Ok(result);
        }

        /// <summary>
        /// Actualiza un cliente existente
        /// </summary>
        /// <param name="id">ID del cliente</param>
        /// <param name="clienteDto">Datos actualizados del cliente</param>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PutCliente(int id, ClienteUpdateDto clienteDto)
        {
            if (id != clienteDto.IdCliente)
            {
                return BadRequest(new { Message = "El ID en la URL no coincide con el ID del cliente" });
            }

            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
            {
                return NotFound();
            }

            // Validar que la persona exista
            if (!await _context.Personas.AnyAsync(p => p.IdPersona == clienteDto.IdPersona))
            {
                return BadRequest(new { Message = "La persona especificada no existe" });
            }

            cliente.IdPersona = clienteDto.IdPersona;
            _context.Entry(cliente).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClienteExists(id))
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
        /// Registra un nuevo cliente
        /// </summary>
        /// <param name="clienteDto">Datos del nuevo cliente</param>
        /// <returns>Cliente creado</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Cliente>> PostCliente(ClienteCreateDto clienteDto)
        {
            // Validar campos requeridos de Persona
            if (string.IsNullOrWhiteSpace(clienteDto.Pnombre) || string.IsNullOrWhiteSpace(clienteDto.Papellido) ||
                string.IsNullOrWhiteSpace(clienteDto.Snombre) || string.IsNullOrWhiteSpace(clienteDto.Sapellido))
            {
                return BadRequest(new { Message = "Pnombre, Snombre, Papellido y Sapellido son obligatorios." });
            }

            // Validar formato de Email si se proporciona
            if (!string.IsNullOrWhiteSpace(clienteDto.Email) && !IsValidEmail(clienteDto.Email))
            {
                return BadRequest(new { Message = "Formato de Email inválido." });
            }

            // Validar FechaNacimiento si se proporciona
            if (clienteDto.FechaNacimiento.HasValue && clienteDto.FechaNacimiento > DateOnly.FromDateTime(DateTime.Today))
            {
                return BadRequest(new { Message = "FechaNacimiento no puede estar en el futuro." });
            }

            // Verificar si ya existe una Persona con el mismo Email
            if (!string.IsNullOrWhiteSpace(clienteDto.Email) &&
                await _context.Personas.AnyAsync(p => p.Email == clienteDto.Email))
            {
                return Conflict(new { Message = "Ya existe una persona con este Email." });
            }

            // Validar los números de teléfono si se proporcionan
            if (clienteDto.Telefonos != null && clienteDto.Telefonos.Any())
            {
                foreach (var numero in clienteDto.Telefonos)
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
                    .Where(t => clienteDto.Telefonos.Contains(t.Numero))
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
                    Pnombre = clienteDto.Pnombre,
                    Snombre = clienteDto.Snombre,
                    Papellido = clienteDto.Papellido,
                    Sapellido = clienteDto.Sapellido,
                    Email = clienteDto.Email,
                    FechaNacimiento = clienteDto.FechaNacimiento
                };

                _context.Personas.Add(persona);
                await _context.SaveChangesAsync();

                // Crear los Teléfonos asociados a la Persona
                if (clienteDto.Telefonos != null && clienteDto.Telefonos.Any())
                {
                    foreach (var numero in clienteDto.Telefonos)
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

                // Crear el Cliente asociado a la Persona recién creada
                var cliente = new Cliente
                {
                    IdPersona = persona.IdPersona,
                    FechaRegistro = DateOnly.FromDateTime(DateTime.Now)
                };

                // Validar que la persona no sea ya cliente (por seguridad)
                if (await _context.Clientes.AnyAsync(c => c.IdPersona == persona.IdPersona))
                {
                    await transaction.RollbackAsync();
                    return BadRequest(new { Message = "Esta persona ya está registrada como cliente." });
                }

                _context.Clientes.Add(cliente);
                await _context.SaveChangesAsync();

                // Confirmar la transacción
                await transaction.CommitAsync();

                return CreatedAtAction("GetCliente", new { id = cliente.IdCliente }, cliente);
            }
            catch (DbUpdateException ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { Message = "Error al guardar los datos.", Error = ex.Message });
            }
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

        // Método auxiliar para validar número de teléfono (reutilizado del controlador Telefono)
        private bool EsNumeroTelefonoValido(string numero)
        {
            return !string.IsNullOrWhiteSpace(numero) && numero.All(char.IsDigit) && numero.Length >= 8;
        }

        /// <summary>
        /// Elimina un cliente
        /// </summary>
        /// <param name="id">ID del cliente a eliminar</param>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteCliente(int id)
        {
            var cliente = await _context.Clientes
                .Include(c => c.Facturas)
                .FirstOrDefaultAsync(c => c.IdCliente == id);

            if (cliente == null)
            {
                return NotFound(new { Message = $"Cliente con ID {id} no encontrado" });
            }

            // Verificar si tiene facturas asociadas
            if (cliente.Facturas.Any())
            {
                return BadRequest(new { Message = "No se puede eliminar el cliente porque tiene facturas asociadas" });
            }

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ClienteExists(int id)
        {
            return _context.Clientes.Any(e => e.IdCliente == id);
        }
    }

    // DTOs para Clientes
    public class ClienteListDto
    {
        /// <example>1</example>
        public int IdCliente { get; set; }

        /// <example>Juan Pérez</example>
        public string NombreCompleto { get; set; }

        /// <example>juan.perez@example.com</example>
        public string Email { get; set; }

        /// <example>2023-01-15</example>
        public DateOnly FechaRegistro { get; set; }

        /// <example>["555-1234567", "555-7654321"]</example>
        public List<string> Telefonos { get; set; }
    }

    public class ClienteDetailDto
    {
        /// <example>1</example>
        public int IdCliente { get; set; }

        public PersonaDto Persona { get; set; }

        /// <example>2023-01-15</example>
        public DateOnly FechaRegistro { get; set; }

        public List<TelefonoDto> Telefonos { get; set; }
    }

    public class ClienteCreateDto
    {
        /// <summary>
        /// ID de la persona que será cliente
        /// </summary>
        /// <example>1</example>
        [Required]
        public string Pnombre { get; set; }
        public string Snombre { get; set; }
        public string Papellido { get; set; }
        public string Sapellido { get; set; }
        public string? Email { get; set; }
        public DateOnly? FechaNacimiento { get; set; }
        public List<string> Telefonos { get; set; } = new List<string>();
    }

    public class ClienteUpdateDto
    {
        /// <example>1</example>
        [Required]
        public int IdCliente { get; set; }

        /// <example>1</example>
        [Required]
        public int IdPersona { get; set; }
    }

    public class PersonaDto
    {
        /// <example>1</example>
        public int IdPersona { get; set; }

        /// <example>Juan</example>
        public string PrimerNombre { get; set; }

        /// <example>Carlos</example>
        public string SegundoNombre { get; set; }

        /// <example>Pérez</example>
        public string PrimerApellido { get; set; }

        /// <example>Gómez</example>
        public string SegundoApellido { get; set; }

        /// <example>juan.perez@example.com</example>
        public string Email { get; set; }

        /// <example>1985-05-15</example>
        public DateOnly? FechaNacimiento { get; set; }
    }

    public class TelefonoDto
    {
        /// <example>1</example>
        public int IdTelefono { get; set; }

        /// <example>555-1234567</example>
        public string Numero { get; set; }
    }
}