using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ControlAsistenciaAPI.Data;
using ControlAsistenciaAPI.Models;

namespace ControlAsistenciaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocentesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DocentesController> _logger;

        public DocentesController(ApplicationDbContext context, ILogger<DocentesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetDocentes()
        {
            try
            {
                var docentes = await _context.Docentes
                    .Where(d => d.Activo)
                    .Select(d => new
                    {
                        d.Id,
                        d.CodigoDocente,
                        d.Nombre,
                        d.Apellido,
                        Email = d.Email ?? "",
                        Telefono = d.Telefono ?? "",
                        d.Activo,
                        d.FechaRegistro
                    })
                    .ToListAsync();

                return Ok(docentes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener docentes");
                return StatusCode(500, new { error = "Error interno del servidor" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetDocente(int id)
        {
            try
            {
                var docente = await _context.Docentes
                    .Where(d => d.Id == id && d.Activo)
                    .Select(d => new
                    {
                        d.Id,
                        d.CodigoDocente,
                        d.Nombre,
                        d.Apellido,
                        Email = d.Email ?? "",
                        Telefono = d.Telefono ?? "",
                        d.Activo,
                        d.FechaRegistro
                    })
                    .FirstOrDefaultAsync();

                if (docente == null)
                {
                    return NotFound(new { error = "Docente no encontrado" });
                }

                return docente;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al obtener docente con ID {id}");
                return StatusCode(500, new { error = "Error interno del servidor" });
            }
        }

        [HttpPost]
        public async Task<ActionResult<Docente>> PostDocente(Docente docente)
        {
            try
            {
                // Validaciones básicas
                if (string.IsNullOrWhiteSpace(docente.CodigoDocente) ||
                    string.IsNullOrWhiteSpace(docente.Nombre) ||
                    string.IsNullOrWhiteSpace(docente.Apellido))
                {
                    return BadRequest(new { error = "Código, nombre y apellido son obligatorios" });
                }

                docente.FechaRegistro = DateTime.Now;
                docente.Activo = true;

                _context.Docentes.Add(docente);
                await _context.SaveChangesAsync();

                return CreatedAtAction("GetDocente", new { id = docente.Id }, docente);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear docente");
                return StatusCode(500, new { error = "Error interno del servidor" });
            }
        }
    }
}