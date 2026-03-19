using _20241930024_EldaVelasquez_WebApiCRUDLibros.Application.DTOs;
using _20241930024_EldaVelasquez_WebApiCRUDLibros.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace _20241930024_EldaVelasquez_WebApiCRUDLibros.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly CategoriaAppService _categoriaAppService;

        public CategoriasController(CategoriaAppService categoriaAppService)
        {
            _categoriaAppService = categoriaAppService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categorias = await _categoriaAppService.ObtenerTodasAsync();
            return Ok(categorias);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CrearCategoriaDto dto)
        {
            try
            {
                var categoria = await _categoriaAppService.AgregarAsync(dto);
                return CreatedAtAction(nameof(GetAll), new { id = categoria.Id }, categoria);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}
