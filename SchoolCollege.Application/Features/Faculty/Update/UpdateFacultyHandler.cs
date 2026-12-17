using MediatR;
using SchoolCollege.Application.Repository;

namespace SchoolCollege.Application.Features.Faculty.Update
{
    public class UpdateFacultyHandler : IRequestHandler<UpdateFacultyRequest, UpdateFacultyResponse>
    {
        private readonly IFacultyRepository _repository;
        public UpdateFacultyHandler(IFacultyRepository repository) => _repository = repository;

        public async Task<UpdateFacultyResponse> Handle(UpdateFacultyRequest request, CancellationToken cancellationToken)
        {
            var faculty = await _repository.GetByIdAsync(request.Id);
            if (faculty == null)
                return new UpdateFacultyResponse { IsSuccess = false, Message = "Faculty member not found." };

            faculty.FirstName = request.FirstName.Trim(); faculty.LastName = request.LastName?.Trim();
            faculty.Email = request.Email.Trim(); faculty.Mobile = request.Mobile?.Trim();
            faculty.Designation = request.Designation.Trim(); faculty.Department = request.Department?.Trim();
            faculty.Qualification = request.Qualification?.Trim(); faculty.ExperienceYears = request.ExperienceYears;
            faculty.Biography = request.Biography?.Trim(); faculty.ProfileImage = request.ProfileImage?.Trim();
            faculty.Specialization = request.Specialization?.Trim(); faculty.LinkedInUrl = request.LinkedInUrl?.Trim();
            faculty.OtherProfileUrl = request.OtherProfileUrl?.Trim(); faculty.DisplayOrder = request.DisplayOrder;
            faculty.IsActive = request.IsActive; faculty.ModifiedDate = DateTime.UtcNow;
            await _repository.UpdateAsync(faculty);
            return new UpdateFacultyResponse { IsSuccess = true, Message = "Faculty member updated successfully." };
        }
    }
}