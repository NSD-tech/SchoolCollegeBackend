using MediatR;
using SchoolCollege.Application.Repository;

namespace SchoolCollege.Application.Features.Contact.Update
{
    public class UpdateContactHandler
        : IRequestHandler<UpdateContactRequest, UpdateContactResponse>
    {
        private readonly IContactRepository _repository;

        public UpdateContactHandler(IContactRepository repository)
        {
            _repository = repository;
        }

        public async Task<UpdateContactResponse> Handle(
            UpdateContactRequest request, CancellationToken cancellationToken)
        {
            var contact = await _repository.GetByIdAsync(request.Id);

            if (contact == null || !contact.IsActive)
                return new UpdateContactResponse
                {
                    IsSuccess = false,
                    Id = request.Id,
                    Message = "Active contact record not found."
                };

            if (!string.IsNullOrWhiteSpace(request.Status))
                contact.Status = request.Status.Trim();

            if (!string.IsNullOrWhiteSpace(request.AdminReply))
            {
                contact.AdminReply = request.AdminReply.Trim();
                contact.IsReplied = true;
                contact.RepliedDate = DateTime.UtcNow;

                if (string.IsNullOrWhiteSpace(request.Status))
                    contact.Status = "Replied";
            }

            contact.ModifiedDate = DateTime.UtcNow;
            await _repository.UpdateAsync(contact);

            return new UpdateContactResponse
            {
                IsSuccess = true,
                Id = contact.Id,
                Message = "Contact record updated successfully."
            };
        }
    }
}