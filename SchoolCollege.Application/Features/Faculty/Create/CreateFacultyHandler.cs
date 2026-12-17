using MediatR;
using SchoolCollege.Application.Repository;
using FacultyEntity = SchoolCollege.Domain.Entities.Faculty;

namespace SchoolCollege.Application.Features.Faculty.Create
{
    public class CreateFacultyHandler : IRequestHandler<CreateFacultyRequest, CreateFacultyResponse>
    {
        private readonly IFacultyRepository _repository;
        public CreateFacultyHandler(IFacultyRepository repository) => _repository = repository;

        public async Task<CreateFacultyResponse> Handle(CreateFacultyRequest request, CancellationToken cancellationToken)
        {
            var faculty = new FacultyEntity
            {
                FirstName = request.FirstName.Trim(), LastName = request.LastName?.Trim(),
                Email = request.Email.Trim(), Mobile = request.Mobile?.Trim(),
                Designation = request.Designation.Trim(), Department = request.Department?.Trim(),
                Qualification = request.Qualification?.Trim(), ExperienceYears = request.ExperienceYears,
                Biography = request.Biography?.Trim(), ProfileImage = request.ProfileImage?.Trim(),
                Specialization = request.Specialization?.Trim(), LinkedInUrl = request.LinkedInUrl?.Trim(),
                OtherProfileUrl = request.OtherProfileUrl?.Trim(), DisplayOrder = request.DisplayOrder,
                CreatedDate = DateTime.UtcNow, IsActive = true
            };
            await _repository.AddAsync(faculty);
            return new CreateFacultyResponse
            {
                Id = faculty.Id, FirstName = faculty.FirstName, LastName = faculty.LastName,
                Email = faculty.Email, Designation = faculty.Designation, Department = faculty.Department,
                Message = "Faculty member created successfully."
            };
        }
    }
}