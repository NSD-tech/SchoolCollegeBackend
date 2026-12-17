using SchoolCollege.Domain.Entities;

namespace SchoolCollege.Application.Repository
{
    public interface IFacultyRepository
    {
        Task AddAsync(Faculty faculty);
        Task<(List<Faculty> Faculties, int TotalCount)> GetAllAsync(string? search, string? department, string? designation, bool? isActive, int pageNumber, int pageSize);
        Task<Faculty?> GetByIdAsync(string id);
        Task UpdateAsync(Faculty faculty);
        Task<bool> DeleteAsync(string id);
    }
}