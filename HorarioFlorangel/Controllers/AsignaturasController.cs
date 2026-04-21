using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HorarioFlorangel.Models;
using System.Text.Json;

namespace HorarioFlorangel.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AsignaturasController : ControllerBase
    {
        private readonly HorarioDbContext _context;

        public AsignaturasController(HorarioDbContext context)
        {
            _context = context;
        }

        // GET: api/Asignaturas
        [HttpGet]
        public async Task<IActionResult> GetAsignaturas()
        {
            var content  = await _context.Asignaturas.ToListAsync();

            var result = JsonSerializer.Serialize(content);

            return Ok(result);
        }

        // GET: api/Asignaturas/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAsignatura(long id)
        {
            var asignatura = await _context.Asignaturas.FindAsync(id);

            if (asignatura == null)
            {
                return NotFound();
            }

            return  Ok(JsonSerializer.Serialize(asignatura));
        }

        // PUT: api/Asignaturas/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAsignatura(long id,[FromBody] string content)
        {
            var asignatura = JsonSerializer.Deserialize<Models.Asignatura>(content);

            if (asignatura == null)
                return BadRequest();

            if (id != asignatura.Id)
            {
                return BadRequest();
            }

            _context.Entry(asignatura).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AsignaturaExists(id))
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

        // POST: api/Asignaturas
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Asignatura>> PostAsignatura([FromBody] string asignatura)
        {
            var content = JsonSerializer.Deserialize<Asignatura>(asignatura);

            if(content == null)
                return BadRequest();

            _context.Asignaturas.Add(content);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetAsignatura", new { id = content.Id }, content);
        }

        // DELETE: api/Asignaturas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsignatura(long id)
        {
            var asignatura = await _context.Asignaturas.FindAsync(id);
            if (asignatura == null)
            {
                return NotFound();
            }

            _context.Asignaturas.Remove(asignatura);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AsignaturaExists(long id)
        {
            return _context.Asignaturas.Any(e => e.Id == id);
        }
    }
}
