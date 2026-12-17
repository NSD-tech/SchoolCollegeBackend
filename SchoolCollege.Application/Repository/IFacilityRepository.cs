using SchoolCollege.Domain.Entities;
namespace SchoolCollege.Application.Repository
{
    public interface IFacilityRepository
    {
        Task AddAsync(Facility facility);
        Task<(List<Facility> Facilities, int TotalCount)> GetAllAsync(string? search, string? facilityType, bool? isActive, int pageNumber, int pageSize);
        Task<Facility?> GetByIdAsync(string id);
        Task UpdateAsync(Facility facility);
        Task<bool> DeleteAsync(string id);
    }
}