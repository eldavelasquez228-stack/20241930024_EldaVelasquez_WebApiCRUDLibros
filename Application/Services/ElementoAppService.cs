using _20241930024_EldaVelasquez_WebApiCRUDLibros.Application.DTOs;
using _20241930024_EldaVelasquez_WebApiCRUDLibros.Domain.Entities;
using _20241930024_EldaVelasquez_WebApiCRUDLibros.Domain.Interfaces;
using _20241930024_EldaVelasquez_WebApiCRUDLibros.Domain.Services;

namespace _20241930024_EldaVelasquez_WebApiCRUDLibros.Application.Services
{
    public class ElementoAppService
    {
        private readonly IElementoRepository _elementoRepository;
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly ElementoDomainService _elementoDomainService;

        public ElementoAppService(IElementoRepository elementoRepository, ICategoriaRepository categoriaRepository, ElementoDomainService elementoDomainService)
        {
            _elementoRepository = elementoRepository;
            _categoriaRepository = categoriaRepository;
            _elementoDomainService = elementoDomainService;
        }

        public async Task<IEnumerable<ElementoDto>> ObtenerTodosAsync()
        {
            var elementos = await _elementoRepository.GetAllAsync();
            return elementos.Select(e => new ElementoDto
            {
                Id = e.Id,
                Nombre = e.Nombre,
                Descripcion = e.Descripcion,
                CategoriaId = e.CategoriaId,
                NombreCategoria = e.Categoria?.Nombre ?? string.Empty,
                Activo = e.Activo
            });
        }

        public async Task<ElementoDto?> ObtenerPorIdAsync(int id)
        {
            var elemento = await _elementoRepository.GetByIdAsync(id);
            if (elemento == null) return null;

            return new ElementoDto
            {
                Id = elemento.Id,
                Nombre = elemento.Nombre,
                Descripcion = elemento.Descripcion,
                CategoriaId = elemento.CategoriaId,
                NombreCategoria = elemento.Categoria?.Nombre ?? string.Empty,
                Activo = elemento.Activo
            };
        }

        public async Task<ElementoDto> AgregarAsync(CrearElementoDto dto)
        {
            var categoria = await _categoriaRepository.GetByIdAsync(dto.CategoriaId);
            if (categoria == null)
                throw new ArgumentException("La categoría especificada no existe.");

            var elemento = new Elemento
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                CategoriaId = dto.CategoriaId,
                Activo = true
            };

            _elementoDomainService.Validar(elemento);

            await _elementoRepository.AddAsync(elemento);
            await _elementoRepository.SaveChangesAsync();

            return new ElementoDto
            {
                Id = elemento.Id,
                Nombre = elemento.Nombre,
                Descripcion = elemento.Descripcion,
                CategoriaId = elemento.CategoriaId,
                NombreCategoria = categoria.Nombre,
                Activo = elemento.Activo
            };
        }

        public async Task<ElementoDto?> ActualizarAsync(int id, ActualizarElementoDto dto)
        {
            var elemento = await _elementoRepository.GetByIdAsync(id);
            if (elemento == null) return null;

            var categoria = await _categoriaRepository.GetByIdAsync(dto.CategoriaId);
            if (categoria == null)
                throw new ArgumentException("La categoría especificada no existe.");

            elemento.Nombre = dto.Nombre;
            elemento.Descripcion = dto.Descripcion;
            elemento.CategoriaId = dto.CategoriaId;
            elemento.Activo = dto.Activo;

            _elementoDomainService.Validar(elemento);

            await _elementoRepository.UpdateAsync(elemento);
            await _elementoRepository.SaveChangesAsync();

            return new ElementoDto
            {
                Id = elemento.Id,
                Nombre = elemento.Nombre,
                Descripcion = elemento.Descripcion,
                CategoriaId = elemento.CategoriaId,
                NombreCategoria = categoria.Nombre,
                Activo = elemento.Activo
            };
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var elemento = await _elementoRepository.GetByIdAsync(id);
            if (elemento == null) return false;

            await _elementoRepository.DeleteAsync(elemento);
            await _elementoRepository.SaveChangesAsync();
            return true;
        }
    }
}
