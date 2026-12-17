using MediatR;
using SchoolCollege.Application.Repository;

namespace SchoolCollege.Application.Features.Course.Delete
{
    public class DeleteCourseHandler : IRequestHandler<DeleteCourseRequest, DeleteCourseResponse>
    {
        private readonly ICourseRepository _repository;
        public DeleteCourseHandler(ICourseRepository repository) => _repository = repository;

        public async Task<DeleteCourseResponse> Handle(DeleteCourseRequest request, CancellationToken cancellationToken)
        {
            var deleted = await _repository.DeleteAsync(request.Id);
            return new DeleteCourseResponse
            {
                IsSuccess = deleted, Id = request.Id,
                Message = deleted ? "Course deleted successfully." : "Course not found."
            };
        }
    }
}