using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IAJURIDICA_BackendDef.Models;

namespace IAJURIDICA_BackendDef.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClausulaController : ControllerBase
    {
        private readonly LegalAIDbContext _context;
        public ClausulaController(LegalAIDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Clausula>>> GetClausulas()
        {
            return await _context.Clausulas.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Clausula>> GetClausula(int id)
        {
            var clausula = await _context.Clausulas.FindAsync(id);
            if (clausula == null) return NotFound();
            return clausula;
        }

        [HttpPost]
        public async Task<ActionResult<Clausula>> PostClausula(Clausula clausula)
        {
            _context.Clausulas.Add(clausula);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetClausula), new { id = clausula.idClausula }, clausula);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutClausula(int id, Clausula clausula)
        {
            if (id != clausula.idClausula) return BadRequest();
            _context.Entry(clausula).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Clausulas.Any(e => e.idClausula == id)) return NotFound();
                else throw;
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClausula(int id)
        {
            var clausula = await _context.Clausulas.FindAsync(id);
            if (clausula == null) return NotFound();
            _context.Clausulas.Remove(clausula);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
