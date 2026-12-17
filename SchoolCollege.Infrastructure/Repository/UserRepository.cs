using Microsoft.EntityFrameworkCore;
using SchoolCollege.Application.Repository;
using SchoolCollege.Domain.Entities;
using SchoolCollege.Infrastructure.Context;

namespace SchoolCollege.Infrastructure.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly SchoolCollegeDbContext _context;

        public UserRepository(SchoolCollegeDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(x => x.Email == email);
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);

            await _context.SaveChangesAsync();
        }

        public async Task<User?> GetByIdAsync(string id)
        {
            return await _context.Users
                .FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task UpdateAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }


        public async Task<(List<User> Users, int TotalCount)> GetAllAsync(
            string? search,
            bool? isActive,
            int pageNumber,
            int pageSize)
        {
            var query = _context.Users.AsNoTracking().AsQueryable();

            // Search by first name, last name or email
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    x.FirstName.Contains(search) ||
                    (x.LastName != null && x.LastName.Contains(search)) ||
                    x.Email.Contains(search));
            }

            // Filter by active or inactive status
            if (isActive.HasValue)
            {
                query = query.Where(x => x.IsActive == isActive.Value);
            }

            // Get total records before pagination
            int totalCount = await query.CountAsync();

            // Retrieve paginated records
            var users = await query
                .OrderByDescending(x => x.CreatedDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (users, totalCount);
        }

    }
}