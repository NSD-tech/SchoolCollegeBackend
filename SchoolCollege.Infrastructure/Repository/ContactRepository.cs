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
    }
}