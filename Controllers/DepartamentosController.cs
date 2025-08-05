using System;
using System.Collections.Generic;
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
    /// Controlador para gestionar departamentos del cine
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class DepartamentosController : ControllerBase
    {
        private readonly TuDbContext _context;

        public DepartamentosController(TuDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene todos los departamentos
        /// </summary>
        /// <returns>Lista de departamentos con información básica</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<DepartamentoListDto>>> GetDepartamentos()
        {
            return await _context.Departamentos
                .Select(d => new DepartamentoListDto
                {
                    IdDepartamento = d.IdDepartamento,
                    Nombre = d.Nombre,
                    CantidadEmpleados = d.EmpleadosDepartamentos.Count
                })
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene un departamento específico por ID
        /// </summary>
        /// <param name="id">ID del departamento</param>
        /// <returns>Información detallada del departamento</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DepartamentoDetailDto>> GetDepartamento(int id)
        {
            var departamento = await _context.Departamentos
                .Include(d => d.EmpleadosDepartamentos)
                    .ThenInclude(ed => ed.IdEmpleadoNavigation)
                        .ThenInclude(e => e.IdPersonaNavigation)
                .FirstOrDefaultAsync(d => d.IdDepartamento == id);

            if (departamento == null)
            {
                return NotFound(new { Message = $"Departamento con ID {id} no encontrado" });
            }

            var result = new DepartamentoDetailDto
            {
                IdDepartamento = departamento.IdDepartamento,
                Nombre = departamento.Nombre,
                Empleados = departamento.EmpleadosDepartamentos.Select(ed => new EmpleadoEnDepartamentoDto
                {
                    IdEmpleado = ed.IdEmpleado,
                    NombreCompleto = $"{ed.IdEmpleadoNavigation.IdPersonaNavigation.Pnombre} {ed.IdEmpleadoNavigation.IdPersonaNavigation.Papellido}",
                    Puesto = ed.IdEmpleadoNavigation.Puesto,
                    FechaAsignacion = ed.FechaAsignacion
                }).ToList()
            };

            return Ok(result);
        }

        /// <summary>
        /// Actualiza un departamento existente
        /// </summary>
        /// <param name="id">ID del departamento</param>
        /// <param name="departamentoDto">Datos actualizados del departamento</param>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PutDepartamento(int id, DepartamentoUpdateDto departamentoDto)
        {
            if (id != departamentoDto.IdDepartamento)
            {
                return BadRequest(new { Message = "El ID en la URL no coincide con el ID del departamento" });
            }

            var departamento = await _context.Departamentos.FindAsync(id);
            if (departamento == null)
            {
                return NotFound();
            }

            // Validar que el nombre no esté siendo usado por otro departamento
            if (await _context.Departamentos.AnyAsync(d => d.Nombre == departamentoDto.Nombre && d.IdDepartamento != id))
            {
                return BadRequest(new { Message = "Ya existe un departamento con ese nombre" });
            }

            departamento.Nombre = departamentoDto.Nombre;
            _context.Entry(departamento).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DepartamentoExists(id))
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
        /// Crea un nuevo departamento
        /// </summary>
        /// <param name="departamentoDto">Datos del nuevo departamento</param>
        /// <returns>Departamento creado</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Departamento>> PostDepartamento(DepartamentoCreateDto departamentoDto)
        {
            // Validar que el nombre no exista ya
            if (await _context.Departamentos.AnyAsync(d => d.Nombre == departamentoDto.Nombre))
            {
                return BadRequest(new { Message = "Ya existe un departamento con ese nombre" });
            }

            var departamento = new Departamento
            {
                Nombre = departamentoDto.Nombre
            };

            _context.Departamentos.Add(departamento);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetDepartamento", new { id = departamento.IdDepartamento }, departamento);
        }

        /// <summary>
        /// Elimina un departamento
        /// </summary>
        /// <param name="id">ID del departamento a eliminar</param>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeleteDepartamento(int id)
        {
            var departamento = await _context.Departamentos
                .Include(d => d.EmpleadosDepartamentos)
                .FirstOrDefaultAsync(d => d.IdDepartamento == id);

            if (departamento == null)
            {
                return NotFound(new { Message = $"Departamento con ID {id} no encontrado" });
            }

            // Verificar si tiene empleados asociados
            if (departamento.EmpleadosDepartamentos.Any())
            {
                return BadRequest(new { Message = "No se puede eliminar el departamento porque tiene empleados asignados" });
            }

            _context.Departamentos.Remove(departamento);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool DepartamentoExists(int id)
        {
            return _context.Departamentos.Any(e => e.IdDepartamento == id);
        }
    }

    // DTOs para Departamentos
    public class DepartamentoListDto
    {
        /// <example>1</example>
        public int IdDepartamento { get; set; }

        /// <example>Taquilla</example>
        public string Nombre { get; set; }

        /// <example>5</example>
        public int CantidadEmpleados { get; set; }
    }

    public class DepartamentoDetailDto
    {
        /// <example>1</example>
        public int IdDepartamento { get; set; }

        /// <example>Taquilla</example>
        public string Nombre { get; set; }

        public List<EmpleadoEnDepartamentoDto> Empleados { get; set; }
    }

    public class EmpleadoEnDepartamentoDto
    {
        /// <example>1</example>
        public int IdEmpleado { get; set; }

        /// <example>Juan Pérez</example>
        public string NombreCompleto { get; set; }

        /// <example>Cajero</example>
        public string Puesto { get; set; }

        /// <example>2023-01-15</example>
        public DateOnly FechaAsignacion { get; set; }
    }

    public class DepartamentoCreateDto
    {
        /// <summary>
        /// Nombre del departamento (debe ser único)
        /// </summary>
        /// <example>Limpieza</example>
        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Nombre { get; set; }
    }

    public class DepartamentoUpdateDto
    {
        /// <example>1</example>
        [Required]
        public int IdDepartamento { get; set; }

        /// <example>Taquilla Premium</example>
        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Nombre { get; set; }
    }
}