using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swagger.Data;
using Swagger.Models;
using Swagger.Services;

namespace Swagger.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstudiantesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly CacheService _cache;
        private const string CacheKey = "estudiantes";

        public EstudiantesController(AppDbContext context, CacheService cache)
        {
            _context = context;
            _cache = cache;
        }

        // GET — Con caché que se renueva automáticamente cada 1 hora
        [HttpGet]
        public async Task<ActionResult<List<Estudiante>>> Get()
        {
            var cached = await _cache.GetAsync<List<Estudiante>>(CacheKey);
            if (cached != null)
                return Ok(cached);

            var estudiantes = await _context.Estudiantes.ToListAsync();
            await _cache.SetWithExpirationAsync(CacheKey, estudiantes);
            return Ok(estudiantes);
        }

        // GET — Sin caché (siempre va a la BD)
        [HttpGet("sincache")]
        public async Task<ActionResult<List<Estudiante>>> GetSinCache()
        {
            var estudiantes = await _context.Estudiantes.ToListAsync();
            return Ok(estudiantes);
        }

        // GET por ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Estudiante>> Get(int id)
        {
            var estudiante = await _context.Estudiantes.FindAsync(id);
            if (estudiante == null)
                return NotFound();
            return estudiante;
        }

        // POST — Crea, actualiza caché con los nuevos datos y expira en 1 hora
        [HttpPost]
        public async Task<ActionResult<Estudiante>> Post(Estudiante estudiante)
        {
            _context.Estudiantes.Add(estudiante);
            await _context.SaveChangesAsync();

            // Actualiza la caché con los datos nuevos y expiración de 1 hora
            var estudiantes = await _context.Estudiantes.ToListAsync();
            await _cache.SetWithExpirationAsync(CacheKey, estudiantes);

            return CreatedAtAction(nameof(Get), new { id = estudiante.Id }, estudiante);
        }

        // PUT — Actualiza, renueva caché con los datos modificados y expira en 1 hora
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Estudiante estudiante)
        {
            if (id != estudiante.Id)
                return BadRequest();
            _context.Entry(estudiante).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            // Actualiza la caché con los datos modificados y expiración de 1 hora
            var estudiantes = await _context.Estudiantes.ToListAsync();
            await _cache.SetWithExpirationAsync(CacheKey, estudiantes);

            return NoContent();
        }

        // DELETE — Elimina estudiante y limpia caché, se renueva en 3 horas
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var estudiante = await _context.Estudiantes.FindAsync(id);
            if (estudiante == null)
                return NotFound();
            _context.Estudiantes.Remove(estudiante);
            await _context.SaveChangesAsync();

            // Actualiza la caché con los datos restantes y expiración de 3 horas
            var estudiantes = await _context.Estudiantes.ToListAsync();
            await _cache.SetWithExpiration3HoursAsync(CacheKey, estudiantes);

            return NoContent();
        }

        // DELETE — Limpia la caché cada 3 horas automáticamente
        [HttpDelete("limpiar-cache-3horas")]
        public async Task<IActionResult> LimpiarCache3Horas()
        {
            var estudiantes = await _context.Estudiantes.ToListAsync();
            await _cache.SetWithExpiration3HoursAsync(CacheKey, estudiantes);
            return Ok(new { mensaje = "Caché renovada con expiración de 3 horas" });
        }

        // DELETE — Limpia la caché manualmente
        [HttpDelete("limpiar-cache-manual")]
        public async Task<IActionResult> LimpiarCacheManual()
        {
            await _cache.RemoveAsync(CacheKey);
            return Ok(new { mensaje = "Caché limpiada manualmente" });
        }
    }
}