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
    public class PersonasController : ControllerBase
    {
        private readonly TuDbContext _context;

        public PersonasController(TuDbContext context)
        {
            _context = context;
        }

        // GET: api/Personas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Persona>>> GetPersonas()
        {
            return await _context.Personas
                .Include(p => p.Telefonos)
                .ToListAsync();
        }

        // GET: api/Personas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Persona>> GetPersona(int id)
        {
            var persona = await _context.Personas
                .Include(p => p.Telefonos)
                .FirstOrDefaultAsync(p => p.IdPersona == id);

            if (persona == null)
            {
                return NotFound();
            }

            return persona;
        }

        // PUT: api/Personas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPersona(int id, Persona persona)
        {
            if (id != persona.IdPersona)
            {
                return BadRequest("The provided ID does not match the Persona ID.");
            }

            // Validate required fields
            if (string.IsNullOrWhiteSpace(persona.Pnombre) || string.IsNullOrWhiteSpace(persona.Papellido) ||
                string.IsNullOrWhiteSpace(persona.Snombre) || string.IsNullOrWhiteSpace(persona.Sapellido))
            {
                return BadRequest("Pnombre, Snombre, Papellido, and Sapellido are required.");
            }

            // Validate Email format if provided
            if (!string.IsNullOrWhiteSpace(persona.Email) && !IsValidEmail(persona.Email))
            {
                return BadRequest("Invalid Email format.");
            }

            // Validate FechaNacimiento if provided
            if (persona.FechaNacimiento.HasValue && persona.FechaNacimiento > DateOnly.FromDateTime(DateTime.Today))
            {
                return BadRequest("FechaNacimiento cannot be in the future.");
            }

            // Prevent overposting by explicitly setting properties
            var existingPersona = await _context.Personas.FindAsync(id);
            if (existingPersona == null)
            {
                return NotFound();
            }

            existingPersona.Pnombre = persona.Pnombre;
            existingPersona.Snombre = persona.Snombre;
            existingPersona.Papellido = persona.Papellido;
            existingPersona.Sapellido = persona.Sapellido;
            existingPersona.Email = persona.Email;
            existingPersona.FechaNacimiento = persona.FechaNacimiento;

            _context.Entry(existingPersona).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PersonaExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // POST: api/Personas
        [HttpPost]
        public async Task<ActionResult<Persona>> PostPersona(Persona persona)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(persona.Pnombre) || string.IsNullOrWhiteSpace(persona.Papellido) ||
                string.IsNullOrWhiteSpace(persona.Snombre) || string.IsNullOrWhiteSpace(persona.Sapellido))
            {
                return BadRequest("Pnombre, Snombre, Papellido, and Sapellido are required.");
            }

            // Validate Email format if provided
            if (!string.IsNullOrWhiteSpace(persona.Email) && !IsValidEmail(persona.Email))
            {
                return BadRequest("Invalid Email format.");
            }

            // Validate FechaNacimiento if provided
            if (persona.FechaNacimiento.HasValue && persona.FechaNacimiento > DateOnly.FromDateTime(DateTime.Today))
            {
                return BadRequest("FechaNacimiento cannot be in the future.");
            }

            // Check for duplicate Email if provided
            if (!string.IsNullOrWhiteSpace(persona.Email) &&
                await _context.Personas.AnyAsync(p => p.Email == persona.Email))
            {
                return Conflict("A Persona with this Email already exists.");
            }

            _context.Personas.Add(persona);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (PersonaExists(persona.IdPersona))
                {
                    return Conflict();
                }
                throw;
            }

            return CreatedAtAction(nameof(GetPersona), new { id = persona.IdPersona }, persona);
        }

        // DELETE: api/Personas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePersona(int id)
        {
            var persona = await _context.Personas.FindAsync(id);
            if (persona == null)
            {
                return NotFound();
            }

            // Check for dependent records
            if (await _context.Actores.AnyAsync(a => a.IdPersona == id) ||
                await _context.Clientes.AnyAsync(c => c.IdPersona == id) ||
                await _context.Directores.AnyAsync(d => d.IdPersona == id) ||
                await _context.Empleados.AnyAsync(e => e.IdPersona == id))
            {
                return BadRequest("Cannot delete Persona with associated Actores, Clientes, Directores, or Empleados.");
            }

            _context.Personas.Remove(persona);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PersonaExists(int id)
        {
            return _context.Personas.Any(e => e.IdPersona == id);
        }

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
    }
}

