using MediatR;
using SchoolCollege.Application.Repository;
namespace SchoolCollege.Application.Features.Newsletter.Delete
{
    public class DeleteNewsletterHandler : IRequestHandler<DeleteNewsletterRequest, DeleteNewsletterResponse>
    {
        private readonly INewsletterRepository _repository;
        public DeleteNewsletterHandler(INewsletterRepository repository) => _repository = repository;
        public async Task<DeleteNewsletterResponse> Handle(DeleteNewsletterRequest request, CancellationToken cancellationToken)
        {
            var deleted = await _repository.DeleteAsync(request.Id);
            return deleted
                ? new DeleteNewsletterResponse { IsSuccess = true, Message = "Subscriber deactivated successfully." }
                : new DeleteNewsletterResponse { IsSuccess = false, Message = "Subscriber not found or already inactive." };
        }
    }
}