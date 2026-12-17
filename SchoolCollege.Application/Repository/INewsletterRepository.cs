using SchoolCollege.Domain.Entities;
namespace SchoolCollege.Application.Repository
{
    public interface INewsletterRepository
    {
        Task AddAsync(Newsletter newsletter);
        Task<(List<Newsletter> Items, int TotalCount)> GetAllAsync(string? search, bool? isSubscribed, int pageNumber, int pageSize);
        Task<Newsletter?> GetByIdAsync(string id);
        Task<Newsletter?> GetByEmailAsync(string email);
        Task<Newsletter?> GetByUnsubscribeTokenAsync(Guid token);
        Task UpdateAsync(Newsletter newsletter);
        Task<bool> DeleteAsync(string id);
    }
}