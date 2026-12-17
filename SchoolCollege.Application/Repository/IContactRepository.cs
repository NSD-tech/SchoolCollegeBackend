using SchoolCollege.Domain.Entities;

namespace SchoolCollege.Application.Repository
{
    public interface IContactRepository
    {
        Task AddAsync(Contact contact);
    }
}