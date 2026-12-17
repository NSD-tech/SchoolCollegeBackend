
using SchoolCollege.Domain.Entities;

namespace SchoolCollege.Application.Repository
{
    public interface IAdmissionRepository
    {
        Task AddAsync(Admission admission);

        Task<(List<Admission> Admissions, int TotalCount)> GetAllAsync(
            string? search,
            string? applicationStatus,
            bool? isActive,
            int pageNumber,
            int pageSize);

        Task<Admission?> GetByIdAsync(string id);

        Task UpdateAsync(Admission admission);

        Task<bool> DeleteAsync(string id);
    }
}
