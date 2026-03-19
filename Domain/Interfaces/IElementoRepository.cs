using _20241930024_EldaVelasquez_WebApiCRUDLibros.Domain.Entities;

namespace _20241930024_EldaVelasquez_WebApiCRUDLibros.Domain.Interfaces
{
    public interface IElementoRepository
    {
        Task<IEnumerable<Elemento>> GetAllAsync();
        Task<Elemento?> GetByIdAsync(int id);
        Task AddAsync(Elemento elemento);
        Task UpdateAsync(Elemento elemento);
        Task DeleteAsync(Elemento elemento);
        Task SaveChangesAsync();
    }
}
