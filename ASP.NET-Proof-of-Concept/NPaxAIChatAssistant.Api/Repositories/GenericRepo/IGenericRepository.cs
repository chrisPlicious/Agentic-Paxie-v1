namespace NPaxAIChatAssistant.Api.Repositories.GenericRepo
{
    public interface IGenericRepository<T> where T : class
    {
        public Task<T> AddAsync(T entity);
        public Task<T?> GetByIdAsync(int id);
        public Task<T> UpdateAsync(T entity);
        public Task<IEnumerable<T>> GetAllAsync();
        public Task<IEnumerable<T>> GetAllIgnoreQueryFiltersAsync();
        Task<IEnumerable<T>> GetPagedItems(int pageNumber, int pageSize = 10);
        Task<double> CountNumberOfPages(int pageSize = 10);
        Task ContextSaveChangesAsync();
    }
}
