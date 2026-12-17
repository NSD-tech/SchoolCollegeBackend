using Microsoft.EntityFrameworkCore;
using SchoolCollege.Application.Repository;
using SchoolCollege.Domain.Entities;
using SchoolCollege.Infrastructure.Context;
namespace SchoolCollege.Infrastructure.Repository
{
    public class NewsletterRepository : INewsletterRepository
    {
        private readonly SchoolCollegeDbContext _context;
        public NewsletterRepository(SchoolCollegeDbContext context) => _context = context;
        public async Task AddAsync(Newsletter newsletter)
        {
            await _context.Newsletters.AddAsync(newsletter);
            await _context.SaveChangesAsync();
        }
        public async Task<(List<Newsletter> Items, int TotalCount)> GetAllAsync(string? search, bool? isSubscribed, int pageNumber, int pageSize)
        {
            var query = _context.Newsletters.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(x => x.Email.Contains(term) || (x.FullName != null && x.FullName.Contains(term)));
            }
            if (isSubscribed.HasValue) query = query.Where(x => x.IsSubscribed == isSubscribed.Value);
            var count = await query.CountAsync();
            var items = await query.OrderByDescending(x => x.SubscribedDate)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return (items, count);
        }
        public Task<Newsletter?> GetByIdAsync(string id) =>
            _context.Newsletters.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        public Task<Newsletter?> GetByEmailAsync(string email) =>
            _context.Newsletters.FirstOrDefaultAsync(x => x.Email == email);
        public Task<Newsletter?> GetByUnsubscribeTokenAsync(Guid token) =>
            _context.Newsletters.FirstOrDefaultAsync(x => x.UnsubscribeToken == token);
        public async Task UpdateAsync(Newsletter newsletter)
        {
            _context.Newsletters.Update(newsletter);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> DeleteAsync(string id)
        {
            var item = await _context.Newsletters.FirstOrDefaultAsync(x => x.Id == id);
            if (item == null || !item.IsActive) return false;
            item.IsActive = false;
            item.IsSubscribed = false;
            item.UnsubscribedDate = DateTime.UtcNow;
            item.ModifiedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}