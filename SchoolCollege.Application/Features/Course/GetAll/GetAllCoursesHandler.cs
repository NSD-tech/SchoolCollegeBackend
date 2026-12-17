using MediatR;
using SchoolCollege.Application.Repository;

namespace SchoolCollege.Application.Features.Course.GetAll
{
    public class GetAllCoursesHandler : IRequestHandler<GetAllCoursesRequest, GetAllCoursesResponse>
    {
        private readonly ICourseRepository _repository;
        public GetAllCoursesHandler(ICourseRepository repository) => _repository = repository;

        public async Task<GetAllCoursesResponse> Handle(GetAllCoursesRequest request, CancellationToken cancellationToken)
        {
            var page = Math.Max(1, request.PageNumber);
            var size = Math.Clamp(request.PageSize, 1, 100);
            var (items, count) = await _repository.GetAllAsync(
                request.Search, request.Department, request.IsAdmissionOpen, request.IsActive, page, size);
            return new GetAllCoursesResponse
            {
                TotalCount = count, PageNumber = page, PageSize = size,
                Courses = items.Select(x => new CourseItemResponse
                {
                    Id = x.Id, CourseName = x.CourseName, CourseCode = x.CourseCode,
                    Description = x.Description, Department = x.Department, Duration = x.Duration,
                    Fees = x.Fees, Eligibility = x.Eligibility, ImagePath = x.ImagePath,
                    TotalSeats = x.TotalSeats, IsAdmissionOpen = x.IsAdmissionOpen,
                    IsActive = x.IsActive, CreatedDate = x.CreatedDate
                }).ToList()
            };
        }
    }
}