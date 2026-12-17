using MediatR;
using SchoolCollege.Application.Repository;
using ContactEntity = SchoolCollege.Domain.Entities.Contact;

namespace SchoolCollege.Application.Features.Contact.Create
{
    public class CreateContactHandler
        : IRequestHandler<CreateContactRequest, CreateContactResponse>
    {
        private readonly IContactRepository _repository;

        public CreateContactHandler(IContactRepository repository)
        {
            _repository = repository;
        }

        public async Task<CreateContactResponse> Handle(
            CreateContactRequest request,
            CancellationToken cancellationToken)
        {
            var contact = new ContactEntity
            {
                FullName = request.FullName.Trim(),
                Email = request.Email.Trim(),
                Mobile = request.Mobile?.Trim(),
                Subject = request.Subject.Trim(),
                Message = request.Message.Trim(),
                Status = "New",
                IsReplied = false,
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            };

            await _repository.AddAsync(contact);

            return new CreateContactResponse
            {
                Id = contact.Id,
                FullName = contact.FullName,
                Email = contact.Email,
                Subject = contact.Subject,
                Status = contact.Status,
                CreatedDate = contact.CreatedDate,
                Message = "Contact message submitted successfully."
            };
        }
    }
}