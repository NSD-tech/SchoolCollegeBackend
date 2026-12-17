using Microsoft.EntityFrameworkCore;
using SchoolCollege.Application.Repository;
using SchoolCollege.Domain.Entities;
using SchoolCollege.Infrastructure.Context;
namespace SchoolCollege.Infrastructure.Repository
{
    public class FacilityRepository : IFacilityRepository
    {
        private readonly SchoolCollegeDbContext _context;
        public FacilityRepository(SchoolCollegeDbContext context) => _context = context;
        public async Task AddAsync(Facility facility)
        {
            await _context.Facilities.AddAsync(facility);
            await _context.SaveChangesAsync();
        }
        public async Task<(List<Facility> Facilities, int TotalCount)> GetAllAsync(string? search, string? facilityType, bool? isActive, int pageNumber, int pageSize)
        {
            var query = _context.Facilities.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(x => x.FacilityName.Contains(term) || x.Description.Contains(term) ||
                    (x.Location != null && x.Location.Contains(term)));
            }
            if (!string.IsNullOrWhiteSpace(facilityType))
                query = query.Where(x => x.FacilityType == facilityType.Trim());
            if (isActive.HasValue) query = query.Where(x => x.IsActive == isActive.Value);
            var count = await query.CountAsync();
            var data = await query.OrderBy(x => x.DisplayOrder).ThenBy(x => x.FacilityName)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return (data, count);
        }
        public Task<Facility?> GetByIdAsync(string id) =>
            _context.Facilities.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        public async Task UpdateAsync(Facility facility)
        {
            _context.Facilities.Update(facility);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> DeleteAsync(string id)
        {
            var item = await _context.Facilities.FirstOrDefaultAsync(x => x.Id == id);
            if (item == null || !item.IsActive) return false;
            item.IsActive = false;
            item.ModifiedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}