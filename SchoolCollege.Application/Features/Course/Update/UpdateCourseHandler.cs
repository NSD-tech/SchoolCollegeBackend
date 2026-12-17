using MediatR;
using SchoolCollege.Application.Repository;

namespace SchoolCollege.Application.Features.Course.Update
{
    public class UpdateCourseHandler : IRequestHandler<UpdateCourseRequest, UpdateCourseResponse>
    {
        private readonly ICourseRepository _repository;
        public UpdateCourseHandler(ICourseRepository repository) => _repository = repository;

        public async Task<UpdateCourseResponse> Handle(UpdateCourseRequest request, CancellationToken cancellationToken)
        {
            var x = await _repository.GetByIdAsync(request.Id);
            if (x == null || !x.IsActive)
                return new UpdateCourseResponse { IsSuccess = false, Id = request.Id, Message = "Active course not found." };
            x.CourseName = request.CourseName.Trim(); x.CourseCode = request.CourseCode?.Trim();
            x.Description = request.Description.Trim(); x.Department = request.Department?.Trim();
            x.Duration = request.Duration?.Trim(); x.Fees = request.Fees;
            x.Eligibility = request.Eligibility?.Trim(); x.ImagePath = request.ImagePath?.Trim();
            x.TotalSeats = request.TotalSeats; x.IsAdmissionOpen = request.IsAdmissionOpen;
            x.ModifiedDate = DateTime.UtcNow;
            await _repository.UpdateAsync(x);
            return new UpdateCourseResponse { IsSuccess = true, Id = x.Id, Message = "Course updated successfully." };
        }
    }
}