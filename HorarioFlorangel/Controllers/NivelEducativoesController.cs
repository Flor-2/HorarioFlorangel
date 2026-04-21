using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HorarioFlorangel.Models;

namespace HorarioFlorangel.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NivelEducativoesController : ControllerBase
    {
        private readonly HorarioDbContext _context;

        public NivelEducativoesController(HorarioDbContext context)
        {
            _context = context;
        }

        // GET: api/NivelEducativoes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<NivelEducativo>>> GetNivelEducativos()
        {
            return await _context.NivelEducativos.ToListAsync();
        }

        // GET: api/NivelEducativoes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<NivelEducativo>> GetNivelEducativo(long id)
        {
            var nivelEducativo = await _context.NivelEducativos.FindAsync(id);

            if (nivelEducativo == null)
            {
                return NotFound();
            }

            return nivelEducativo;
        }

        // PUT: api/NivelEducativoes/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutNivelEducativo(long id, NivelEducativo nivelEducativo)
        {
            if (id != nivelEducativo.Id)
            {
                return BadRequest();
            }

            _context.Entry(nivelEducativo).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!NivelEducativoExists(id))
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

        // POST: api/NivelEducativoes
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<NivelEducativo>> PostNivelEducativo(NivelEducativo nivelEducativo)
        {
            _context.NivelEducativos.Add(nivelEducativo);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetNivelEducativo", new { id = nivelEducativo.Id }, nivelEducativo);
        }

        // DELETE: api/NivelEducativoes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNivelEducativo(long id)
        {
            var nivelEducativo = await _context.NivelEducativos.FindAsync(id);
            if (nivelEducativo == null)
            {
                return NotFound();
            }

            _context.NivelEducativos.Remove(nivelEducativo);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool NivelEducativoExists(long id)
        {
            return _context.NivelEducativos.Any(e => e.Id == id);
        }
    }
}
