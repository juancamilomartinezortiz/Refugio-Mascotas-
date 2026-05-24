public interface IGenericRepository<T> where T : class
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    // Cambia esto de Task<int> a Task<T>
    Task<T> AddAsync(T entity); 
    Task<int> UpdateAsync(T entity);
    Task<int> DeleteAsync(int id);
}