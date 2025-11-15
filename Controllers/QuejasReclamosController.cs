using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ControlAsistenciaAPI.Data;
using ControlAsistenciaAPI.Models;

namespace ControlAsistenciaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuejasReclamosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public QuejasReclamosController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<QuejaReclamo>>> GetQuejasReclamos()
        {
            return await _context.QuejasReclamos
                .Include(q => q.Docente)
                .Include(q => q.Periodo)
                .Include(q => q.Carrera)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<QuejaReclamo>> GetQuejaReclamo(int id)
        {
            var quejaReclamo = await _context.QuejasReclamos
                .Include(q => q.Docente)
                .Include(q => q.Periodo)
                .Include(q => q.Carrera)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (quejaReclamo == null)
            {
                return NotFound();
            }

            return quejaReclamo;
        }

        [HttpPost]
        public async Task<ActionResult<QuejaReclamo>> PostQuejaReclamo(QuejaReclamo quejaReclamo)
        {
            quejaReclamo.FechaCreacion = DateTime.Now;
            quejaReclamo.Estado = "Pendiente";

            _context.QuejasReclamos.Add(quejaReclamo);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetQuejaReclamo", new { id = quejaReclamo.Id }, quejaReclamo);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutQuejaReclamo(int id, QuejaReclamo quejaReclamo)
        {
            if (id != quejaReclamo.Id)
            {
                return BadRequest();
            }

            _context.Entry(quejaReclamo).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!QuejaReclamoExists(id))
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

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuejaReclamo(int id)
        {
            var quejaReclamo = await _context.QuejasReclamos.FindAsync(id);
            if (quejaReclamo == null)
            {
                return NotFound();
            }

            _context.QuejasReclamos.Remove(quejaReclamo);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool QuejaReclamoExists(int id)
        {
            return _context.QuejasReclamos.Any(e => e.Id == id);
        }
    }
}