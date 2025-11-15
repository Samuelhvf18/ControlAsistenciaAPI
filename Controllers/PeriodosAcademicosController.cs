using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ControlAsistenciaAPI.Data;
using ControlAsistenciaAPI.Models;

namespace ControlAsistenciaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PeriodosAcademicosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PeriodosAcademicosController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PeriodoAcademico>>> GetPeriodosAcademicos()
        {
            return await _context.PeriodosAcademicos.Where(p => p.Activo).ToListAsync();
        }
    }
}