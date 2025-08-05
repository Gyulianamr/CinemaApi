using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;
using CinemaApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CinemaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BoletosController : ControllerBase
    {
        private readonly TuDbContext _context;
        private readonly IConfiguration _configuration;

        public BoletosController(TuDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // GET: api/Boletos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Boleto>>> GetBoletos()
        {
            return await _context.Boletos
                .Include(b => b.IdButacaNavigation)
                .Include(b => b.IdFuncionNavigation)
                    .ThenInclude(f => f.IdCarteleraNavigation)
                    .ThenInclude(c => c.IdPeliculaNavigation)
                .Include(b => b.IdTipoEntradaNavigation)
                .ToListAsync();
        }

        // GET: api/Boletos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Boleto>> GetBoleto(int id)
        {
            var boleto = await _context.Boletos
                .Include(b => b.IdButacaNavigation)
                .Include(b => b.IdFuncionNavigation)
                .Include(b => b.IdTipoEntradaNavigation)
                .FirstOrDefaultAsync(b => b.IdBoleto == id);

            if (boleto == null)
            {
                return NotFound();
            }

            return boleto;
        }

        // POST: api/Boletos/Comprar
        [HttpPost("Comprar")]
        public async Task<IActionResult> ComprarBoleto([FromBody] CompraBoletoRequest request)
        {
            using (var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();

                using (var command = new SqlCommand("sp_ComprarBoleto", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Parámetros de entrada
                    command.Parameters.AddWithValue("@IdCliente", request.IdCliente);
                    command.Parameters.AddWithValue("@IdFuncion", request.IdFuncion);
                    command.Parameters.AddWithValue("@IdButacas", string.Join(",", request.IdButacas));
                    command.Parameters.AddWithValue("@IdTipoEntrada", request.IdTipoEntrada);
                    command.Parameters.AddWithValue("@IdMetodoPago", request.IdMetodoPago);
                    command.Parameters.AddWithValue("@IdEmpleado", request.IdEmpleado);

                    if (request.IdPromocion.HasValue)
                        command.Parameters.AddWithValue("@IdPromocion", request.IdPromocion);
                    else
                        command.Parameters.AddWithValue("@IdPromocion", DBNull.Value);

                    // Parámetros de salida
                    var idFacturaParam = new SqlParameter("@IdFactura", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    var mensajeParam = new SqlParameter("@Mensaje", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output };

                    command.Parameters.Add(idFacturaParam);
                    command.Parameters.Add(mensajeParam);

                    try
                    {
                        await command.ExecuteNonQueryAsync();

                        var idFactura = (int)idFacturaParam.Value;
                        var mensaje = mensajeParam.Value.ToString();

                        if (idFactura == 0)
                        {
                            return BadRequest(new { Message = mensaje });
                        }

                        return Ok(new
                        {
                            IdFactura = idFactura,
                            Message = mensaje,
                            Boletos = await GetBoletosPorFactura(idFactura)
                        });
                    }
                    catch (SqlException ex)
                    {
                        return BadRequest(new { Message = ex.Message });
                    }
                }
            }
        }

        // PUT: api/Boletos/5/Reembolsar
        [HttpPut("{id}/Reembolsar")]
        public async Task<IActionResult> ReembolsarBoleto(int id)
        {
            var boleto = await _context.Boletos.FindAsync(id);
            if (boleto == null)
            {
                return NotFound();
            }

            // Verificar si el boleto ya está cancelado
            if (boleto.EstadoBoleto == "Cancelado")
            {
                return BadRequest(new { Message = "El boleto ya ha sido cancelado anteriormente." });
            }

            // Iniciar transacción
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // 1. Actualizar estado del boleto
                    boleto.EstadoBoleto = "Cancelado";
                    _context.Entry(boleto).State = EntityState.Modified;

                    // 2. Liberar la butaca
                    var butaca = await _context.Butacas.FindAsync(boleto.IdButaca);
                    if (butaca != null)
                    {
                        butaca.Disponible = true;
                        _context.Entry(butaca).State = EntityState.Modified;
                    }

                    // 3. Buscar la factura asociada
                    var facturaBoleto = await _context.FacturasBoletos
                        .FirstOrDefaultAsync(fb => fb.IdBoleto == id);

                    if (facturaBoleto != null)
                    {
                        // 4. Actualizar el monto total de la factura
                        var factura = await _context.Facturas.FindAsync(facturaBoleto.IdFactura);
                        if (factura != null)
                        {
                            factura.MontoTotal -= facturaBoleto.Subtotal;
                            _context.Entry(factura).State = EntityState.Modified;
                        }

                        // 5. Eliminar la relación en FacturasBoletos
                        _context.FacturasBoletos.Remove(facturaBoleto);
                    }

                    // 6. Eliminar promociones aplicadas al boleto
                    var promocionesBoleto = await _context.PromocionesBoletos
                        .Where(pb => pb.IdBoleto == id)
                        .ToListAsync();

                    if (promocionesBoleto.Any())
                    {
                        _context.PromocionesBoletos.RemoveRange(promocionesBoleto);
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return Ok(new { Message = "Boleto reembolsado exitosamente." });
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    return BadRequest(new { Message = $"Error al reembolsar el boleto: {ex.Message}" });
                }
            }
        }

        private async Task<List<Boleto>> GetBoletosPorFactura(int idFactura)
        {
            return await _context.FacturasBoletos
                .Where(fb => fb.IdFactura == idFactura)
                .Include(fb => fb.IdBoletoNavigation)
                    .ThenInclude(b => b.IdButacaNavigation)
                .Include(fb => fb.IdBoletoNavigation)
                    .ThenInclude(b => b.IdFuncionNavigation)
                    .ThenInclude(f => f.IdCarteleraNavigation)
                    .ThenInclude(c => c.IdPeliculaNavigation)
                .Include(fb => fb.IdBoletoNavigation)
                    .ThenInclude(b => b.IdTipoEntradaNavigation)
                .Select(fb => fb.IdBoletoNavigation)
                .ToListAsync();
        }
    }

    public class CompraBoletoRequest
    {
        public int IdCliente { get; set; }
        public int IdFuncion { get; set; }
        public List<int> IdButacas { get; set; }
        public int IdTipoEntrada { get; set; }
        public int IdMetodoPago { get; set; }
        public int IdEmpleado { get; set; }
        public int? IdPromocion { get; set; }
    }
}