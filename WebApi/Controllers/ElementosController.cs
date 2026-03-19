using _20241930024_EldaVelasquez_WebApiCRUDLibros.Application.DTOs;
using _20241930024_EldaVelasquez_WebApiCRUDLibros.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace _20241930024_EldaVelasquez_WebApiCRUDLibros.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ElementosController : ControllerBase
    {
        private readonly ElementoAppService _elementoAppService;

        public ElementosController(ElementoAppService elementoAppService)
        {
            _elementoAppService = elementoAppService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var elementos = await _elementoAppService.ObtenerTodosAsync();
            return Ok(elementos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var elemento = await _elementoAppService.ObtenerPorIdAsync(id);
            if (elemento == null)
                return NotFound(new { mensaje = "Elemento no encontrado." });

            return Ok(elemento);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CrearElementoDto dto)
        {
            try
            {
                var elemento = await _elementoAppService.AgregarAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = elemento.Id }, elemento);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ActualizarElementoDto dto)
        {
            try
            {
                var elemento = await _elementoAppService.ActualizarAsync(id, dto);
                if (elemento == null)
                    return NotFound(new { mensaje = "Elemento no encontrado." });

                return Ok(elemento);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var resultado = await _elementoAppService.EliminarAsync(id);
            if (!resultado)
                return NotFound(new { mensaje = "Elemento no encontrado." });

            return NoContent();
        }
    }
}
