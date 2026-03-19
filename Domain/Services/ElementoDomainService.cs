using _20241930024_EldaVelasquez_WebApiCRUDLibros.Domain.Entities;

namespace _20241930024_EldaVelasquez_WebApiCRUDLibros.Domain.Services
{
    public class ElementoDomainService
    {
        public void Validar(Elemento elemento)
        {
            if (string.IsNullOrWhiteSpace(elemento.Nombre))
                throw new ArgumentException("El nombre del elemento es obligatorio.");

            if (elemento.Nombre.Length > 500)
                throw new ArgumentException("El nombre del elemento no puede exceder 500 caracteres.");

            if (string.IsNullOrWhiteSpace(elemento.Descripcion))
                throw new ArgumentException("La descripción del elemento es obligatoria.");

            if (elemento.Descripcion.Length > 1000)
                throw new ArgumentException("La descripción no puede exceder 1000 caracteres.");

            if (elemento.CategoriaId <= 0)
                throw new ArgumentException("El elemento debe estar asociado a una categoría válida.");
        }
    }
}
