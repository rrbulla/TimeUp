using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TimeUp.Data;
using TimeUp.Models;

namespace TimeUp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArticulosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ArticulosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("buscar")]
        public async Task<IActionResult> Buscar(byte lista, string? filtro)
        {
            var query = _context.Articulos.AsQueryable();

            query = query.Where(a => a.PNum == lista);

            if (!string.IsNullOrEmpty(filtro))
            {
                query = query.Where(a =>
                    a.mcod.Contains(filtro) || a.mdes.Contains(filtro));
            }

            var resultados = await query.ToListAsync();
            return Ok(resultados);
        }
    }
}
