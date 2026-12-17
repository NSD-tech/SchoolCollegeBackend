using SchoolCollege.Domain.Entities;
namespace SchoolCollege.Application.Repository
{
    public interface INewsEventRepository
    {
        Task AddAsync(NewsEvent newsEvent);
        Task<(List<NewsEvent> Items, int TotalCount)> GetAllAsync(string? search, string? category, bool? isPublished, bool? isFeatured, bool? isActive, int pageNumber, int pageSize);
        Task<NewsEvent?> GetByIdAsync(string id);
        Task UpdateAsync(NewsEvent newsEvent);
        Task<bool> DeleteAsync(string id);
    }
}