using MediatR;
using SchoolCollege.Application.Repository;
namespace SchoolCollege.Application.Features.NewsEvent.Delete
{
    public class DeleteNewsEventHandler : IRequestHandler<DeleteNewsEventRequest, DeleteNewsEventResponse>
    {
        private readonly INewsEventRepository _repository;
        public DeleteNewsEventHandler(INewsEventRepository repository) => _repository = repository;
        public async Task<DeleteNewsEventResponse> Handle(DeleteNewsEventRequest request, CancellationToken cancellationToken)
        {
            var deleted = await _repository.DeleteAsync(request.Id);
            return deleted
                ? new DeleteNewsEventResponse { IsSuccess = true, Message = "News/Event deactivated successfully." }
                : new DeleteNewsEventResponse { IsSuccess = false, Message = "News/Event not found or already inactive." };
        }
    }
}