using _20241930024_EldaVelasquez_WebApiCRUDLibros.Application.DTOs;
using _20241930024_EldaVelasquez_WebApiCRUDLibros.Domain.Entities;
using _20241930024_EldaVelasquez_WebApiCRUDLibros.Domain.Interfaces;
using _20241930024_EldaVelasquez_WebApiCRUDLibros.Domain.Services;

namespace _20241930024_EldaVelasquez_WebApiCRUDLibros.Application.Services
{
    public class CategoriaAppService
    {
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly CategoriaDomainService _categoriaDomainService;

        public CategoriaAppService(ICategoriaRepository categoriaRepository, CategoriaDomainService categoriaDomainService)
        {
            _categoriaRepository = categoriaRepository;
            _categoriaDomainService = categoriaDomainService;
        }

        public async Task<IEnumerable<CategoriaDto>> ObtenerTodasAsync()
        {
            var categorias = await _categoriaRepository.GetAllAsync();
            return categorias.Select(c => new CategoriaDto
            {
                Id = c.Id,
                Nombre = c.Nombre,
                Activo = c.Activo
            });
        }

        public async Task<CategoriaDto> AgregarAsync(CrearCategoriaDto dto)
        {
            var categoria = new Categoria
            {
                Nombre = dto.Nombre,
                Activo = true
            };

            _categoriaDomainService.Validar(categoria);

            await _categoriaRepository.AddAsync(categoria);
            await _categoriaRepository.SaveChangesAsync();

            return new CategoriaDto
            {
                Id = categoria.Id,
                Nombre = categoria.Nombre,
                Activo = categoria.Activo
            };
        }
    }
}
