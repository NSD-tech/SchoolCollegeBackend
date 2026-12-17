using Microsoft.EntityFrameworkCore;
using SchoolCollege.Application.Repository;
using SchoolCollege.Domain.Entities;
using SchoolCollege.Infrastructure.Context;

namespace SchoolCollege.Infrastructure.Repository
{
    public class FacultyRepository : IFacultyRepository
    {
        private readonly SchoolCollegeDbContext _context;
        public FacultyRepository(SchoolCollegeDbContext context) => _context = context;

        public async Task AddAsync(Faculty faculty)
        {
            await _context.Faculties.AddAsync(faculty);
            await _context.SaveChangesAsync();
        }

        public async Task<(List<Faculty> Faculties, int TotalCount)> GetAllAsync(
            string? search, string? department, string? designation, bool? isActive,
            int pageNumber, int pageSize)
        {
            var query = _context.Faculties.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(x => x.FirstName.Contains(term) ||
                    (x.LastName != null && x.LastName.Contains(term)) ||
                    x.Email.Contains(term) || x.Designation.Contains(term) ||
                    (x.Specialization != null && x.Specialization.Contains(term)));
            }
            if (!string.IsNullOrWhiteSpace(department))
                query = query.Where(x => x.Department == department.Trim());
            if (!string.IsNullOrWhiteSpace(designation))
                query = query.Where(x => x.Designation == designation.Trim());
            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            var totalCount = await query.CountAsync();
            var faculties = await query.OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.FirstName)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return (faculties, totalCount);
        }

        public Task<Faculty?> GetByIdAsync(string id) =>
            _context.Faculties.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

        public async Task UpdateAsync(Faculty faculty)
        {
            _context.Faculties.Update(faculty);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var faculty = await _context.Faculties.FirstOrDefaultAsync(x => x.Id == id);
            if (faculty == null || !faculty.IsActive) return false;
            faculty.IsActive = false;
            faculty.ModifiedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}