
using Microsoft.EntityFrameworkCore;
using NPaxAIChatAssistant.Api.Data;

namespace NPaxAIChatAssistant.Api.Repositories.GenericRepo
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected AppDbContext _context;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<T> AddAsync(T entity)
        {
            await _context.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<T> UpdateAsync(T entity)
        {
            _context.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<IEnumerable<T>> GetAllAsync() => await _context
            .Set<T>()
            .AsNoTracking()
            .ToListAsync();

        public async Task<T?> GetByIdAsync(int id) => await _context
            .Set<T>()
            .FindAsync(id);

        public async Task<T?> GetByFileNameAsync(string fileName) => await _context
            .Set<T>()
            .FindAsync(fileName);


        public async Task<IEnumerable<T>> GetAllIgnoreQueryFiltersAsync() => await _context
            .Set<T>()
            .IgnoreQueryFilters()
            .AsNoTracking()
            .ToListAsync();

        public virtual async Task<IEnumerable<T>> GetPagedItems(int pageNumber, int pageSize = 10) =>
             await _context.Set<T>()
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
 


        public async Task ContextSaveChangesAsync() => await _context.SaveChangesAsync();

        public async Task<double> CountNumberOfPages(int pageSize = 10)
        {
            double total = Convert.ToDouble(await _context.Set<T>().CountAsync());
            return Math.Ceiling(total / pageSize);
        }

    }
}
