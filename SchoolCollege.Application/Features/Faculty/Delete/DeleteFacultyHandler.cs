using MediatR;
using SchoolCollege.Application.Repository;

namespace SchoolCollege.Application.Features.Faculty.Delete
{
    public class DeleteFacultyHandler : IRequestHandler<DeleteFacultyRequest, DeleteFacultyResponse>
    {
        private readonly IFacultyRepository _repository;
        public DeleteFacultyHandler(IFacultyRepository repository) => _repository = repository;

        public async Task<DeleteFacultyResponse> Handle(DeleteFacultyRequest request, CancellationToken cancellationToken)
        {
            var deleted = await _repository.DeleteAsync(request.Id);
            return deleted
                ? new DeleteFacultyResponse { IsSuccess = true, Message = "Faculty member deactivated successfully." }
                : new DeleteFacultyResponse { IsSuccess = false, Message = "Faculty member not found or already inactive." };
        }
    }
}