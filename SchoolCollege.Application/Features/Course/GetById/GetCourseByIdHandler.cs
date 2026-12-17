using MediatR;
using SchoolCollege.Application.Repository;

namespace SchoolCollege.Application.Features.Course.GetById
{
    public class GetCourseByIdHandler : IRequestHandler<GetCourseByIdRequest, GetCourseByIdResponse>
    {
        private readonly ICourseRepository _repository;
        public GetCourseByIdHandler(ICourseRepository repository) => _repository = repository;

        public async Task<GetCourseByIdResponse> Handle(GetCourseByIdRequest request, CancellationToken cancellationToken)
        {
            var x = await _repository.GetByIdAsync(request.Id);
            if (x == null) return new GetCourseByIdResponse { IsSuccess = false, Message = "Course not found." };
            return new GetCourseByIdResponse
            {
                IsSuccess = true, Message = "Course retrieved successfully.",
                Id = x.Id, CourseName = x.CourseName, CourseCode = x.CourseCode,
                Description = x.Description, Department = x.Department, Duration = x.Duration,
                Fees = x.Fees, Eligibility = x.Eligibility, ImagePath = x.ImagePath,
                TotalSeats = x.TotalSeats, IsAdmissionOpen = x.IsAdmissionOpen, IsActive = x.IsActive
            };
        }
    }
}