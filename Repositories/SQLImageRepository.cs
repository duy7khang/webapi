using Microsoft.EntityFrameworkCore;
using WebAPI.Data;
using WebAPI.Models;

namespace WebAPI.Repositories
{
    public class SQLImageRepository : IImageRepository
    {
        private readonly AppDbContext _context;

        public SQLImageRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Image>> GetAllAsync()
        {
            return await _context.Images.ToListAsync();
        }

        public async Task<Image?> GetByIdAsync(int id)
        {
            return await _context.Images.FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<Image> AddAsync(Image image)
        {
            await _context.Images.AddAsync(image);
            await _context.SaveChangesAsync();
            return image;
        }

        public async Task<Image?> UpdateAsync(Image image)
        {
            var existing = await _context.Images.FindAsync(image.Id);
            if (existing == null) return null;

            existing.FileName = image.FileName;
            existing.Url = image.Url;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Images.FindAsync(id);
            if (existing == null) return false;

            _context.Images.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
