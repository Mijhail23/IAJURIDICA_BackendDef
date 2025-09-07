using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IAJURIDICA_BackendDef.Models;

namespace IAJURIDICA_BackendDef.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RespuestaController : ControllerBase
    {
        private readonly LegalAIDbContext _context;
        public RespuestaController(LegalAIDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Respuesta>>> GetRespuestas()
        {
            return await _context.Respuestas.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Respuesta>> GetRespuesta(int id)
        {
            var respuesta = await _context.Respuestas.FindAsync(id);
            if (respuesta == null) return NotFound();
            return respuesta;
        }

        [HttpPost]
        public async Task<ActionResult<Respuesta>> PostRespuesta(Respuesta respuesta)
        {
            _context.Respuestas.Add(respuesta);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetRespuesta), new { id = respuesta.idRespuesta }, respuesta);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutRespuesta(int id, Respuesta respuesta)
        {
            if (id != respuesta.idRespuesta) return BadRequest();
            _context.Entry(respuesta).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Respuestas.Any(e => e.idRespuesta == id)) return NotFound();
                else throw;
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRespuesta(int id)
        {
            var respuesta = await _context.Respuestas.FindAsync(id);
            if (respuesta == null) return NotFound();
            _context.Respuestas.Remove(respuesta);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
