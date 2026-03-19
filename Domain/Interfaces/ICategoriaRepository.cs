using _20241930024_EldaVelasquez_WebApiCRUDLibros.Domain.Entities;

namespace _20241930024_EldaVelasquez_WebApiCRUDLibros.Domain.Interfaces
{
    public interface ICategoriaRepository
    {
        Task<IEnumerable<Categoria>> GetAllAsync();
        Task<Categoria?> GetByIdAsync(int id);
        Task AddAsync(Categoria categoria);
        Task SaveChangesAsync();
    }
}
