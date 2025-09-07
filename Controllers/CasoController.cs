using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IAJURIDICA_BackendDef.Models;

namespace IAJURIDICA_BackendDef.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CasoController : ControllerBase
    {
        private readonly LegalAIDbContext _context;
        public CasoController(LegalAIDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Caso>>> GetCasos()
        {
            return await _context.Casos.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Caso>> GetCaso(int id)
        {
            var caso = await _context.Casos.FindAsync(id);
            if (caso == null) return NotFound();
            return caso;
        }

        [HttpPost]
        public async Task<ActionResult<Caso>> PostCaso(Caso caso)
        {
            _context.Casos.Add(caso);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCaso), new { id = caso.idCaso }, caso);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCaso(int id, Caso caso)
        {
            if (id != caso.idCaso) return BadRequest();
            _context.Entry(caso).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Casos.Any(e => e.idCaso == id)) return NotFound();
                else throw;
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCaso(int id)
        {
            var caso = await _context.Casos.FindAsync(id);
            if (caso == null) return NotFound();
            _context.Casos.Remove(caso);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
