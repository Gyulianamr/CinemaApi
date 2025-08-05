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
    /// Controlador para gestionar la relación entre empleados y departamentos
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class EmpleadosDepartamentosController : ControllerBase
    {
        private readonly TuDbContext _context;

        public EmpleadosDepartamentosController(TuDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene todas las asignaciones de empleados a departamentos
        /// </summary>
        /// <returns>Lista de asignaciones empleado-departamento</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<EmpleadoDepartamentoDto>>> GetEmpleadosDepartamentos()
        {
            return await _context.EmpleadosDepartamentos
                .Include(ed => ed.IdDepartamentoNavigation)
                .Include(ed => ed.IdEmpleadoNavigation)
                    .ThenInclude(e => e.IdPersonaNavigation)
                .Select(ed => new EmpleadoDepartamentoDto
                {
                    IdAsignacion = $"{ed.IdEmpleado}-{ed.IdDepartamento}",
                    IdEmpleado = ed.IdEmpleado,
                    NombreEmpleado = $"{ed.IdEmpleadoNavigation.IdPersonaNavigation.Pnombre} {ed.IdEmpleadoNavigation.IdPersonaNavigation.Papellido}",
                    IdDepartamento = ed.IdDepartamento,
                    NombreDepartamento = ed.IdDepartamentoNavigation.Nombre,
                    FechaAsignacion = ed.FechaAsignacion
                })
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene una asignación específica por IDs de empleado y departamento
        /// </summary>
        /// <param name="idEmpleado">ID del empleado</param>
        /// <param name="idDepartamento">ID del departamento</param>
        /// <returns>Información detallada de la asignación</returns>
        [HttpGet("{idEmpleado}/{idDepartamento}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EmpleadoDepartamentoDetailDto>> GetEmpleadoDepartamento(int idEmpleado, int idDepartamento)
        {
            var asignacion = await _context.EmpleadosDepartamentos
                .Include(ed => ed.IdDepartamentoNavigation)
                .Include(ed => ed.IdEmpleadoNavigation)
                    .ThenInclude(e => e.IdPersonaNavigation)
                .FirstOrDefaultAsync(ed => ed.IdEmpleado == idEmpleado && ed.IdDepartamento == idDepartamento);

            if (asignacion == null)
            {
                return NotFound(new { Message = $"Asignación no encontrada para empleado {idEmpleado} y departamento {idDepartamento}" });
            }

            var result = new EmpleadoDepartamentoDetailDto
            {
                IdEmpleado = asignacion.IdEmpleado,
                Empleado = new EmpleadoInfoDto
                {
                    NombreCompleto = $"{asignacion.IdEmpleadoNavigation.IdPersonaNavigation.Pnombre} {asignacion.IdEmpleadoNavigation.IdPersonaNavigation.Papellido}",
                    Puesto = asignacion.IdEmpleadoNavigation.Puesto,
                    FechaContratacion = asignacion.IdEmpleadoNavigation.FechaContratacion
                },
                IdDepartamento = asignacion.IdDepartamento,
                Departamento = asignacion.IdDepartamentoNavigation.Nombre,
                FechaAsignacion = asignacion.FechaAsignacion
            };

            return Ok(result);
        }

        /// <summary>
        /// Asigna un empleado a un departamento
        /// </summary>
        /// <param name="asignacionDto">Datos de la asignación</param>
        /// <returns>Asignación creada</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<EmpleadosDepartamento>> PostEmpleadoDepartamento(EmpleadoDepartamentoCreateDto asignacionDto)
        {
            // Validar que el empleado existe
            if (!await _context.Empleados.AnyAsync(e => e.IdEmpleado == asignacionDto.IdEmpleado))
            {
                return BadRequest(new { Message = "El empleado especificado no existe" });
            }

            // Validar que el departamento existe
            if (!await _context.Departamentos.AnyAsync(d => d.IdDepartamento == asignacionDto.IdDepartamento))
            {
                return BadRequest(new { Message = "El departamento especificado no existe" });
            }

            // Validar que no exista ya esta asignación
            if (await _context.EmpleadosDepartamentos.AnyAsync(ed =>
                ed.IdEmpleado == asignacionDto.IdEmpleado &&
                ed.IdDepartamento == asignacionDto.IdDepartamento))
            {
                return BadRequest(new { Message = "Este empleado ya está asignado a este departamento" });
            }

            var asignacion = new EmpleadosDepartamento
            {
                IdEmpleado = asignacionDto.IdEmpleado,
                IdDepartamento = asignacionDto.IdDepartamento,
                FechaAsignacion = DateOnly.FromDateTime(DateTime.Now)
            };

            _context.EmpleadosDepartamentos.Add(asignacion);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetEmpleadoDepartamento),
                new { idEmpleado = asignacion.IdEmpleado, idDepartamento = asignacion.IdDepartamento },
                asignacion);
        }

        /// <summary>
        /// Elimina una asignación de empleado a departamento
        /// </summary>
        /// <param name="idEmpleado">ID del empleado</param>
        /// <param name="idDepartamento">ID del departamento</param>
        [HttpDelete("{idEmpleado}/{idDepartamento}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteEmpleadoDepartamento(int idEmpleado, int idDepartamento)
        {
            var asignacion = await _context.EmpleadosDepartamentos
                .FirstOrDefaultAsync(ed => ed.IdEmpleado == idEmpleado && ed.IdDepartamento == idDepartamento);

            if (asignacion == null)
            {
                return NotFound();
            }

            _context.EmpleadosDepartamentos.Remove(asignacion);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Obtiene todos los empleados de un departamento específico
        /// </summary>
        /// <param name="idDepartamento">ID del departamento</param>
        /// <returns>Lista de empleados del departamento</returns>
        [HttpGet("PorDepartamento/{idDepartamento}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<EmpleadoEnDepartamentoDto>>> GetEmpleadosPorDepartamento(int idDepartamento)
        {
            if (!await _context.Departamentos.AnyAsync(d => d.IdDepartamento == idDepartamento))
            {
                return NotFound(new { Message = $"Departamento con ID {idDepartamento} no encontrado" });
            }

            return await _context.EmpleadosDepartamentos
                .Where(ed => ed.IdDepartamento == idDepartamento)
                .Include(ed => ed.IdEmpleadoNavigation)
                    .ThenInclude(e => e.IdPersonaNavigation)
                .Select(ed => new EmpleadoEnDepartamentoDto
                {
                    IdEmpleado = ed.IdEmpleado,
                    NombreCompleto = $"{ed.IdEmpleadoNavigation.IdPersonaNavigation.Pnombre} {ed.IdEmpleadoNavigation.IdPersonaNavigation.Papellido}",
                    Puesto = ed.IdEmpleadoNavigation.Puesto,
                    FechaAsignacion = ed.FechaAsignacion
                })
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene todos los departamentos de un empleado específico
        /// </summary>
        /// <param name="idEmpleado">ID del empleado</param>
        /// <returns>Lista de departamentos del empleado</returns>
        [HttpGet("PorEmpleado/{idEmpleado}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<DepartamentoDeEmpleadoDto>>> GetDepartamentosPorEmpleado(int idEmpleado)
        {
            if (!await _context.Empleados.AnyAsync(e => e.IdEmpleado == idEmpleado))
            {
                return NotFound(new { Message = $"Empleado con ID {idEmpleado} no encontrado" });
            }

            return await _context.EmpleadosDepartamentos
                .Where(ed => ed.IdEmpleado == idEmpleado)
                .Include(ed => ed.IdDepartamentoNavigation)
                .Select(ed => new DepartamentoDeEmpleadoDto
                {
                    IdDepartamento = ed.IdDepartamento,
                    NombreDepartamento = ed.IdDepartamentoNavigation.Nombre,
                    FechaAsignacion = ed.FechaAsignacion
                })
                .ToListAsync();
        }
    }

    // DTOs para EmpleadosDepartamentos
    public class EmpleadoDepartamentoDto
    {
        /// <example>1-1</example>
        public string IdAsignacion { get; set; }

        /// <example>1</example>
        public int IdEmpleado { get; set; }

        /// <example>Juan Pérez</example>
        public string NombreEmpleado { get; set; }

        /// <example>1</example>
        public int IdDepartamento { get; set; }

        /// <example>Taquilla</example>
        public string NombreDepartamento { get; set; }

        /// <example>2023-01-15</example>
        public DateOnly FechaAsignacion { get; set; }
    }

    public class EmpleadoDepartamentoDetailDto
    {
        /// <example>1</example>
        public int IdEmpleado { get; set; }

        public EmpleadoInfoDto Empleado { get; set; }

        /// <example>1</example>
        public int IdDepartamento { get; set; }

        /// <example>Taquilla</example>
        public string Departamento { get; set; }

        /// <example>2023-01-15</example>
        public DateOnly FechaAsignacion { get; set; }
    }

    public class EmpleadoDepartamentoCreateDto
    {
        /// <summary>
        /// ID del empleado a asignar
        /// </summary>
        /// <example>1</example>
        [Required]
        public int IdEmpleado { get; set; }

        /// <summary>
        /// ID del departamento al que se asigna
        /// </summary>
        /// <example>1</example>
        [Required]
        public int IdDepartamento { get; set; }
    }

    public class EmpleadoInfoDto
    {
        /// <example>Juan Pérez</example>
        public string NombreCompleto { get; set; }

        /// <example>Cajero</example>
        public string Puesto { get; set; }

        /// <example>2022-06-01</example>
        public DateOnly FechaContratacion { get; set; }
    }

  

    public class DepartamentoDeEmpleadoDto
    {
        /// <example>1</example>
        public int IdDepartamento { get; set; }

        /// <example>Taquilla</example>
        public string NombreDepartamento { get; set; }

        /// <example>2023-01-15</example>
        public DateOnly FechaAsignacion { get; set; }
    }
}