using MediatR;
using SchoolCollege.Application.Repository;
using CourseEntity = SchoolCollege.Domain.Entities.Course;

namespace SchoolCollege.Application.Features.Course.Create
{
    public class CreateCourseHandler : IRequestHandler<CreateCourseRequest, CreateCourseResponse>
    {
        private readonly ICourseRepository _repository;
        public CreateCourseHandler(ICourseRepository repository) => _repository = repository;

        public async Task<CreateCourseResponse> Handle(CreateCourseRequest request, CancellationToken cancellationToken)
        {
            var course = new CourseEntity
            {
                CourseName = request.CourseName.Trim(),
                CourseCode = request.CourseCode?.Trim(),
                Description = request.Description.Trim(),
                Department = request.Department?.Trim(),
                Duration = request.Duration?.Trim(),
                Fees = request.Fees,
                Eligibility = request.Eligibility?.Trim(),
                ImagePath = request.ImagePath?.Trim(),
                TotalSeats = request.TotalSeats,
                IsAdmissionOpen = request.IsAdmissionOpen,
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            };
            await _repository.AddAsync(course);
            return new CreateCourseResponse
            {
                Id = course.Id, CourseName = course.CourseName, CourseCode = course.CourseCode,
                Fees = course.Fees, IsAdmissionOpen = course.IsAdmissionOpen,
                Message = "Course created successfully."
            };
        }
    }
}