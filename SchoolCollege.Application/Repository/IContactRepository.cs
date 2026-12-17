using SchoolCollege.Domain.Entities;

namespace SchoolCollege.Application.Repository
{
    public interface IContactRepository
    {
        Task AddAsync(Contact contact);
        Task<(List<Contact> Contacts, int TotalCount)> GetAllAsync(
            string? search, string? status, bool? isActive, int pageNumber, int pageSize);
        Task<Contact?> GetByIdAsync(string id);
        Task UpdateAsync(Contact contact);
        Task<bool> DeleteAsync(string id);
    }
}