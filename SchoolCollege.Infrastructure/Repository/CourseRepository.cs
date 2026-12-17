using Microsoft.EntityFrameworkCore;
using SchoolCollege.Application.Repository;
using SchoolCollege.Domain.Entities;
using SchoolCollege.Infrastructure.Context;

namespace SchoolCollege.Infrastructure.Repository
{
    public class CourseRepository : ICourseRepository
    {
        private readonly SchoolCollegeDbContext _context;
        public CourseRepository(SchoolCollegeDbContext context) => _context = context;

        public async Task AddAsync(Course course)
        {
            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();
        }

        public async Task<(List<Course> Courses, int TotalCount)> GetAllAsync(
            string? search, string? department, bool? isAdmissionOpen,
            bool? isActive, int pageNumber, int pageSize)
        {
            var query = _context.Courses.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(x => x.CourseName.Contains(term) ||
                    (x.CourseCode != null && x.CourseCode.Contains(term)) ||
                    (x.Description != null && x.Description.Contains(term)));
            }
            if (!string.IsNullOrWhiteSpace(department))
                query = query.Where(x => x.Department == department.Trim());
            if (isAdmissionOpen.HasValue)
                query = query.Where(x => x.IsAdmissionOpen == isAdmissionOpen.Value);
            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            var count = await query.CountAsync();
            var courses = await query.OrderBy(x => x.CourseName)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return (courses, count);
        }

        public Task<Course?> GetByIdAsync(string id) =>
            _context.Courses.FirstOrDefaultAsync(x => x.Id == id);

        public async Task UpdateAsync(Course course)
        {
            _context.Courses.Update(course);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var course = await _context.Courses.FirstOrDefaultAsync(x => x.Id == id);
            if (course == null || !course.IsActive) return false;
            course.IsActive = false;
            course.ModifiedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}