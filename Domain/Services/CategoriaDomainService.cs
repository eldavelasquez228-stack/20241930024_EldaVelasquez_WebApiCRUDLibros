using _20241930024_EldaVelasquez_WebApiCRUDLibros.Domain.Entities;

namespace _20241930024_EldaVelasquez_WebApiCRUDLibros.Domain.Services
{
    public class CategoriaDomainService
    {
        public void Validar(Categoria categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.Nombre))
                throw new ArgumentException("El nombre de la categoría es obligatorio.");

            if (categoria.Nombre.Length > 200)
                throw new ArgumentException("El nombre de la categoría no puede exceder 200 caracteres.");
        }
    }
}
