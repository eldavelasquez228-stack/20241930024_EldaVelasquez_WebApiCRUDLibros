using _20241930024_EldaVelasquez_WebApiCRUDLibros.Domain.Entities;
using _20241930024_EldaVelasquez_WebApiCRUDLibros.Domain.Interfaces;
using _20241930024_EldaVelasquez_WebApiCRUDLibros.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace _20241930024_EldaVelasquez_WebApiCRUDLibros.Infrastructure.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly AppDbContext _context;

        public CategoriaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Categoria>> GetAllAsync()
        {
            return await _context.Categorias.ToListAsync();
        }

        public async Task<Categoria?> GetByIdAsync(int id)
        {
            return await _context.Categorias.FindAsync(id);
        }

        public async Task AddAsync(Categoria categoria)
        {
            await _context.Categorias.AddAsync(categoria);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
