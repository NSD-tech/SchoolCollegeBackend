
using MediatR;
using SchoolCollege.Application.Repository;
using AdmissionEntity = SchoolCollege.Domain.Entities.Admission;

namespace SchoolCollege.Application.Features.Admission.Create
{
    public class CreateAdmissionHandler
        : IRequestHandler<CreateAdmissionRequest, CreateAdmissionResponse>
    {
        private readonly IAdmissionRepository _admissionRepository;

        public CreateAdmissionHandler(
            IAdmissionRepository admissionRepository)
        {
            _admissionRepository = admissionRepository;
        }

        public async Task<CreateAdmissionResponse> Handle(
            CreateAdmissionRequest request,
            CancellationToken cancellationToken)
        {
            var admission = new AdmissionEntity
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Mobile = request.Mobile,
                CourseName = request.CourseName,
                Gender = request.Gender,
                DateOfBirth = request.DateOfBirth,
                FatherName = request.FatherName,
                MotherName = request.MotherName,
                Address = request.Address,
                City = request.City,
                State = request.State,
                PostalCode = request.PostalCode,
                PreviousQualification = request.PreviousQualification,
                PreviousPercentage = request.PreviousPercentage,
                UserId = request.UserId,

                ApplicationStatus = "Pending",
                ApplicationDate = DateTime.UtcNow,
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            };

            await _admissionRepository.AddAsync(admission);

            return new CreateAdmissionResponse
            {
                Id = admission.Id,
                FirstName = admission.FirstName,
                Email = admission.Email,
                CourseName = admission.CourseName,
                ApplicationStatus = admission.ApplicationStatus,
                ApplicationDate = admission.ApplicationDate,
                Message = "Admission application submitted successfully."
            };
        }
    }
}
