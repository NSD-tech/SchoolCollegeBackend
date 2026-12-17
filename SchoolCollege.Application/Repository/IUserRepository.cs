using SchoolCollege.Domain.Entities;

namespace SchoolCollege.Application.Repository
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);

        Task AddAsync(User user);

        Task<User?> GetByIdAsync(string id);

        Task UpdateAsync(User user);

        Task<(List<User> Users, int TotalCount)> GetAllAsync(
          string? search,
            bool? isActive,
             int pageNumber,
              int pageSize);
    }
}