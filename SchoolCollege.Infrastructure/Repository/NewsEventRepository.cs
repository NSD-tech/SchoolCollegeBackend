using Microsoft.EntityFrameworkCore;
using SchoolCollege.Application.Repository;
using SchoolCollege.Domain.Entities;
using SchoolCollege.Infrastructure.Context;
namespace SchoolCollege.Infrastructure.Repository
{
    public class NewsEventRepository : INewsEventRepository
    {
        private readonly SchoolCollegeDbContext _context;
        public NewsEventRepository(SchoolCollegeDbContext context) => _context = context;
        public async Task AddAsync(NewsEvent newsEvent)
        {
            await _context.NewsEvents.AddAsync(newsEvent);
            await _context.SaveChangesAsync();
        }
        public async Task<(List<NewsEvent> Items, int TotalCount)> GetAllAsync(string? search, string? category, bool? isPublished, bool? isFeatured, bool? isActive, int pageNumber, int pageSize)
        {
            var query = _context.NewsEvents.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(x => x.Title.Contains(term) || x.Description.Contains(term) ||
                    (x.Venue != null && x.Venue.Contains(term)) ||
                    (x.OrganizedBy != null && x.OrganizedBy.Contains(term)));
            }
            if (!string.IsNullOrWhiteSpace(category)) query = query.Where(x => x.Category == category.Trim());
            if (isPublished.HasValue) query = query.Where(x => x.IsPublished == isPublished.Value);
            if (isFeatured.HasValue) query = query.Where(x => x.IsFeatured == isFeatured.Value);
            if (isActive.HasValue) query = query.Where(x => x.IsActive == isActive.Value);
            var count = await query.CountAsync();
            var items = await query.OrderByDescending(x => x.EventDate)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return (items, count);
        }
        public Task<NewsEvent?> GetByIdAsync(string id) =>
            _context.NewsEvents.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        public async Task UpdateAsync(NewsEvent newsEvent)
        {
            _context.NewsEvents.Update(newsEvent);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> DeleteAsync(string id)
        {
            var item = await _context.NewsEvents.FirstOrDefaultAsync(x => x.Id == id);
            if (item == null || !item.IsActive) return false;
            item.IsActive = false;
            item.IsPublished = false;
            item.ModifiedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}