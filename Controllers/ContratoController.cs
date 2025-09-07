using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IAJURIDICA_BackendDef.Models;

namespace IAJURIDICA_BackendDef.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContratoController : ControllerBase
    {
        private readonly LegalAIDbContext _context;
        public ContratoController(LegalAIDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Contrato>>> GetContratos()
        {
            return await _context.Contratos.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Contrato>> GetContrato(int id)
        {
            var contrato = await _context.Contratos.FindAsync(id);
            if (contrato == null) return NotFound();
            return contrato;
        }

        [HttpPost]
        public async Task<ActionResult<Contrato>> PostContrato(Contrato contrato)
        {
            _context.Contratos.Add(contrato);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetContrato), new { id = contrato.idContrato }, contrato);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutContrato(int id, Contrato contrato)
        {
            if (id != contrato.idContrato) return BadRequest();
            _context.Entry(contrato).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Contratos.Any(e => e.idContrato == id)) return NotFound();
                else throw;
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContrato(int id)
        {
            var contrato = await _context.Contratos.FindAsync(id);
            if (contrato == null) return NotFound();
            _context.Contratos.Remove(contrato);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
