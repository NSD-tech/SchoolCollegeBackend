using Microsoft.EntityFrameworkCore;
using SchoolCollege.Application.Repository;
using SchoolCollege.Domain.Entities;
using SchoolCollege.Infrastructure.Context;
namespace SchoolCollege.Infrastructure.Repository
{
    public class GalleryRepository : IGalleryRepository
    {
        private readonly SchoolCollegeDbContext _context;
        public GalleryRepository(SchoolCollegeDbContext context) => _context = context;
        public async Task AddAsync(Gallery gallery)
        {
            await _context.Galleries.AddAsync(gallery);
            await _context.SaveChangesAsync();
        }
        public async Task<(List<Gallery> Items, int TotalCount)> GetAllAsync(string? search, string? category, string? mediaType, bool? isFeatured, bool? isActive, int pageNumber, int pageSize)
        {
            var query = _context.Galleries.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(x => x.Title.Contains(term) ||
                    (x.Description != null && x.Description.Contains(term)) ||
                    (x.EventName != null && x.EventName.Contains(term)));
            }
            if (!string.IsNullOrWhiteSpace(category)) query = query.Where(x => x.Category == category.Trim());
            if (!string.IsNullOrWhiteSpace(mediaType)) query = query.Where(x => x.MediaType == mediaType.Trim());
            if (isFeatured.HasValue) query = query.Where(x => x.IsFeatured == isFeatured.Value);
            if (isActive.HasValue) query = query.Where(x => x.IsActive == isActive.Value);
            var count = await query.CountAsync();
            var items = await query.OrderBy(x => x.DisplayOrder).ThenByDescending(x => x.EventDate)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return (items, count);
        }
        public Task<Gallery?> GetByIdAsync(string id) =>
            _context.Galleries.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        public async Task UpdateAsync(Gallery gallery)
        {
            _context.Galleries.Update(gallery);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> DeleteAsync(string id)
        {
            var item = await _context.Galleries.FirstOrDefaultAsync(x => x.Id == id);
            if (item == null || !item.IsActive) return false;
            item.IsActive = false;
            item.ModifiedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}