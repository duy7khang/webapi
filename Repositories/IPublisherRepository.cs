using WebAPI.Models;

namespace WebAPI.Repositories
{
    public interface IPublisherRepository
    {
        Task<IEnumerable<Publisher>> GetAllAsync();
        Task<Publisher?> GetByIdAsync(int id);
        Task<Publisher> AddAsync(Publisher publisher);
        Task<Publisher?> UpdateAsync(Publisher publisher);
        Task<bool> DeleteAsync(int id);
    }
}
