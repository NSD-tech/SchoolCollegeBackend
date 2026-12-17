
using Microsoft.EntityFrameworkCore;
using SchoolCollege.Application.Repository;
using SchoolCollege.Domain.Entities;
using SchoolCollege.Infrastructure.Context;

namespace SchoolCollege.Infrastructure.Repository
{
    public class AdmissionRepository : IAdmissionRepository
    {
        private readonly SchoolCollegeDbContext _context;

        public AdmissionRepository(SchoolCollegeDbContext context)
        {
            _context = context;
        }

        // CREATE
        public async Task AddAsync(Admission admission)
        {
            await _context.Admissions.AddAsync(admission);
            await _context.SaveChangesAsync();
        }

        // GET ALL
        public async Task<(List<Admission> Admissions, int TotalCount)> GetAllAsync(
            string? search,
            string? applicationStatus,
            bool? isActive,
            int pageNumber,
            int pageSize)
        {
            var query = _context.Admissions
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    x.FirstName.Contains(search) ||
                    (x.LastName != null && x.LastName.Contains(search)) ||
                    x.Email.Contains(search) ||
                    x.Mobile.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(applicationStatus))
            {
                query = query.Where(x =>
                    x.ApplicationStatus == applicationStatus);
            }

            if (isActive.HasValue)
            {
                query = query.Where(x => x.IsActive == isActive.Value);
            }

            int totalCount = await query.CountAsync();

            var admissions = await query
                .OrderByDescending(x => x.ApplicationDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (admissions, totalCount);
        }

        // GET BY ID
        public async Task<Admission?> GetByIdAsync(string id)
        {
            return await _context.Admissions
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        // UPDATE
        public async Task UpdateAsync(Admission admission)
        {
            _context.Admissions.Update(admission);
            await _context.SaveChangesAsync();
        }

        // SOFT DELETE
        public async Task<bool> DeleteAsync(string id)
        {
            var admission = await _context.Admissions
                .FirstOrDefaultAsync(x => x.Id == id);

            if (admission == null)
                return false;

            admission.IsActive = false;
            admission.ModifiedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
