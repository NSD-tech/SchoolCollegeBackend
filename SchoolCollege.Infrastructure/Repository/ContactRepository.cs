using Microsoft.EntityFrameworkCore;
using SchoolCollege.Application.Repository;
using SchoolCollege.Domain.Entities;
using SchoolCollege.Infrastructure.Context;

namespace SchoolCollege.Infrastructure.Repository
{
    public class ContactRepository : IContactRepository
    {
        private readonly SchoolCollegeDbContext _context;

        public ContactRepository(SchoolCollegeDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Contact contact)
        {
            await _context.Contacts.AddAsync(contact);
            await _context.SaveChangesAsync();
        }

        public async Task<(List<Contact> Contacts, int TotalCount)> GetAllAsync(
            string? search, string? status, bool? isActive, int pageNumber, int pageSize)
        {
            var query = _context.Contacts.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(x =>
                    x.FullName.Contains(term) ||
                    x.Email.Contains(term) ||
                    x.Subject.Contains(term) ||
                    x.Message.Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(x => x.Status == status.Trim());

            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            var totalCount = await query.CountAsync();
            var contacts = await query
                .OrderByDescending(x => x.CreatedDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (contacts, totalCount);
        }

        public async Task<Contact?> GetByIdAsync(string id)
        {
            return await _context.Contacts
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpdateAsync(Contact contact)
        {
            _context.Contacts.Update(contact);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var contact = await _context.Contacts
                .FirstOrDefaultAsync(x => x.Id == id);

            if (contact == null || !contact.IsActive)
                return false;

            contact.IsActive = false;
            contact.ModifiedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}