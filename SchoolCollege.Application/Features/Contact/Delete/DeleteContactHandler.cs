using MediatR;
using SchoolCollege.Application.Repository;

namespace SchoolCollege.Application.Features.Contact.Delete
{
    public class DeleteContactHandler
        : IRequestHandler<DeleteContactRequest, DeleteContactResponse>
    {
        private readonly IContactRepository _repository;

        public DeleteContactHandler(IContactRepository repository)
        {
            _repository = repository;
        }

        public async Task<DeleteContactResponse> Handle(
            DeleteContactRequest request, CancellationToken cancellationToken)
        {
            var deleted = await _repository.DeleteAsync(request.Id);

            return new DeleteContactResponse
            {
                IsSuccess = deleted,
                Id = request.Id,
                Message = deleted
                    ? "Contact record deleted successfully."
                    : "Contact record not found."
            };
        }
    }
}