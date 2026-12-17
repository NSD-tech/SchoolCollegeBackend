using SchoolCollege.Domain.Entities;
namespace SchoolCollege.Application.Repository
{
    public interface IGalleryRepository
    {
        Task AddAsync(Gallery gallery);
        Task<(List<Gallery> Items, int TotalCount)> GetAllAsync(string? search, string? category, string? mediaType, bool? isFeatured, bool? isActive, int pageNumber, int pageSize);
        Task<Gallery?> GetByIdAsync(string id);
        Task UpdateAsync(Gallery gallery);
        Task<bool> DeleteAsync(string id);
    }
}