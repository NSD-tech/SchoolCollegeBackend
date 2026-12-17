using SchoolCollege.Domain.Entities;

namespace SchoolCollege.Application.Repository
{
    public interface ICourseRepository
    {
        Task AddAsync(Course course);
        Task<(List<Course> Courses, int TotalCount)> GetAllAsync(
            string? search, string? department, bool? isAdmissionOpen,
            bool? isActive, int pageNumber, int pageSize);
        Task<Course?> GetByIdAsync(string id);
        Task UpdateAsync(Course course);
        Task<bool> DeleteAsync(string id);
    }
}