using WebAPI.Models;

namespace WebAPI.Repositories
{
    public interface IImageRepository
    {
        Task<IEnumerable<Image>> GetAllAsync();
        Task<Image?> GetByIdAsync(int id);
        Task<Image> AddAsync(Image image);
        Task<Image?> UpdateAsync(Image image);
        Task<bool> DeleteAsync(int id);
    }
}
