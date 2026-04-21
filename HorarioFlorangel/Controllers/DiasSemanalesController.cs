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
    public class DiasSemanalesController : ControllerBase
    {
        private readonly HorarioDbContext _context;

        public DiasSemanalesController(HorarioDbContext context)
        {
            _context = context;
        }

        // GET: api/DiasSemanales
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DiasSemanale>>> GetDiasSemanales()
        {
            return await _context.DiasSemanales.ToListAsync();
        }

        // GET: api/DiasSemanales/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DiasSemanale>> GetDiasSemanale(long id)
        {
            var diasSemanale = await _context.DiasSemanales.FindAsync(id);

            if (diasSemanale == null)
            {
                return NotFound();
            }

            return diasSemanale;
        }

        // PUT: api/DiasSemanales/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDiasSemanale(long id, DiasSemanale diasSemanale)
        {
            if (id != diasSemanale.Id)
            {
                return BadRequest();
            }

            _context.Entry(diasSemanale).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DiasSemanaleExists(id))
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

        // POST: api/DiasSemanales
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<DiasSemanale>> PostDiasSemanale(DiasSemanale diasSemanale)
        {
            _context.DiasSemanales.Add(diasSemanale);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetDiasSemanale", new { id = diasSemanale.Id }, diasSemanale);
        }

        // DELETE: api/DiasSemanales/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDiasSemanale(long id)
        {
            var diasSemanale = await _context.DiasSemanales.FindAsync(id);
            if (diasSemanale == null)
            {
                return NotFound();
            }

            _context.DiasSemanales.Remove(diasSemanale);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool DiasSemanaleExists(long id)
        {
            return _context.DiasSemanales.Any(e => e.Id == id);
        }
    }
}
