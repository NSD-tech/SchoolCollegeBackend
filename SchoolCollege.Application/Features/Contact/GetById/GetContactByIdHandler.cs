using MediatR;
using SchoolCollege.Application.Repository;

namespace SchoolCollege.Application.Features.Contact.GetById
{
    public class GetContactByIdHandler
        : IRequestHandler<GetContactByIdRequest, GetContactByIdResponse>
    {
        private readonly IContactRepository _repository;

        public GetContactByIdHandler(IContactRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetContactByIdResponse> Handle(
            GetContactByIdRequest request, CancellationToken cancellationToken)
        {
            var contact = await _repository.GetByIdAsync(request.Id);

            if (contact == null)
                return new GetContactByIdResponse
                {
                    IsSuccess = false,
                    Message = "Contact record not found."
                };

            return new GetContactByIdResponse
            {
                IsSuccess = true,
                Message = "Contact record retrieved successfully.",
                Id = contact.Id,
                FullName = contact.FullName,
                Email = contact.Email,
                Mobile = contact.Mobile,
                Subject = contact.Subject,
                ContactMessage = contact.Message,
                Status = contact.Status,
                IsReplied = contact.IsReplied,
                RepliedDate = contact.RepliedDate,
                AdminReply = contact.AdminReply,
                CreatedDate = contact.CreatedDate,
                IsActive = contact.IsActive
            };
        }
    }
}