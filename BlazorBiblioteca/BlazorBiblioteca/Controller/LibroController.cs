using BlazorBiblioteca.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BlazorBiblioteca.Context;

namespace BlazorBiblioteca.Controller
{
    [Route("api/[controller]")]
    [ApiController]

    public class LibroController : ControllerBase
    {

        private readonly LibroDBContext _context;

        public LibroController(LibroDBContext context)
        {
            _context = context;
        }

        [HttpPost("LibroAgregar")]

        public async Task<ActionResult<string>> HandleCreateLibro([FromBody] Libro libro)
        {
            await _context.Libros.AddAsync(libro);
            var res = await _context.SaveChangesAsync();

            if (res == 1) return Created();
            else return BadRequest();
        }

        [HttpGet("LibrosListar")]

        public async Task<ActionResult<List<Libro>>> ListarLibros()
        {
            var res = await _context.Libros.ToListAsync();
            return res;
        }

        [HttpDelete("libro/{id}")]

        public async Task<ActionResult<string>> HandleDeleteLibro([FromRoute] int id)
        {
            var find = await _context.Libros.Where(x => x.Id == id).ExecuteDeleteAsync();

            if (find == 1) return Ok();
            else return BadRequest();
        }
    };
}