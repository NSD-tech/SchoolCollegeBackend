using Microsoft.EntityFrameworkCore;
using SchoolCollege.Application.Repository;
using SchoolCollege.Domain.Entities;
using SchoolCollege.Infrastructure.Context;
namespace SchoolCollege.Infrastructure.Repository
{
    public class HeroSlideRepository : IHeroSlideRepository
    {
        private readonly SchoolCollegeDbContext _context;
        public HeroSlideRepository(SchoolCollegeDbContext context) => _context = context;
        public async Task AddAsync(HeroSlide slide)
        {
            await _context.HeroSlides.AddAsync(slide);
            await _context.SaveChangesAsync();
        }
        public async Task<(List<HeroSlide> Items, int TotalCount)> GetAllAsync(string? search, bool? isActiveSlide, bool? isActive, int pageNumber, int pageSize)
        {
            var query = _context.HeroSlides.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(x => x.Title.Contains(term) ||
                    (x.SubTitle != null && x.SubTitle.Contains(term)) ||
                    (x.Description != null && x.Description.Contains(term)));
            }
            if (isActiveSlide.HasValue) query = query.Where(x => x.IsActiveSlide == isActiveSlide.Value);
            if (isActive.HasValue) query = query.Where(x => x.IsActive == isActive.Value);
            var count = await query.CountAsync();
            var items = await query.OrderBy(x => x.DisplayOrder).ThenBy(x => x.Title)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return (items, count);
        }
        public Task<HeroSlide?> GetByIdAsync(string id) =>
            _context.HeroSlides.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        public async Task UpdateAsync(HeroSlide slide)
        {
            _context.HeroSlides.Update(slide);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> DeleteAsync(string id)
        {
            var slide = await _context.HeroSlides.FirstOrDefaultAsync(x => x.Id == id);
            if (slide == null || !slide.IsActive) return false;
            slide.IsActive = false;
            slide.IsActiveSlide = false;
            slide.ModifiedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}