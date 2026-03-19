using _20241930024_EldaVelasquez_WebApiCRUDLibros.Domain.Entities;
using _20241930024_EldaVelasquez_WebApiCRUDLibros.Domain.Interfaces;
using _20241930024_EldaVelasquez_WebApiCRUDLibros.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace _20241930024_EldaVelasquez_WebApiCRUDLibros.Infrastructure.Repositories
{
    public class ElementoRepository : IElementoRepository
    {
        private readonly AppDbContext _context;

        public ElementoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Elemento>> GetAllAsync()
        {
            return await _context.Elementos.Include(e => e.Categoria).ToListAsync();
        }

        public async Task<Elemento?> GetByIdAsync(int id)
        {
            return await _context.Elementos.Include(e => e.Categoria).FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task AddAsync(Elemento elemento)
        {
            await _context.Elementos.AddAsync(elemento);
        }

        public async Task UpdateAsync(Elemento elemento)
        {
            _context.Elementos.Update(elemento);
        }

        public async Task DeleteAsync(Elemento elemento)
        {
            _context.Elementos.Remove(elemento);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
