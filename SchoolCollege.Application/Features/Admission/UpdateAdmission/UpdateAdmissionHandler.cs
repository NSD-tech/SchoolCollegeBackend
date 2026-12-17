
using MediatR;
using SchoolCollege.Application.Repository;

namespace SchoolCollege.Application.Features.Admission.Update
{
    public class UpdateAdmissionHandler
        : IRequestHandler<UpdateAdmissionRequest, UpdateAdmissionResponse>
    {
        private readonly IAdmissionRepository _admissionRepository;

        public UpdateAdmissionHandler(
            IAdmissionRepository admissionRepository)
        {
            _admissionRepository = admissionRepository;
        }

        public async Task<UpdateAdmissionResponse> Handle(
            UpdateAdmissionRequest request,
            CancellationToken cancellationToken)
        {
            var admission = await _admissionRepository.GetByIdAsync(request.Id);

            if (admission == null)
            {
                return new UpdateAdmissionResponse
                {
                    IsSuccess = false,
                    Id = request.Id,
                    Message = "Admission record not found."
                };
            }

            if (!admission.IsActive)
            {
                return new UpdateAdmissionResponse
                {
                    IsSuccess = false,
                    Id = request.Id,
                    Message = "Inactive admission cannot be updated."
                };
            }

            admission.FirstName = request.FirstName;
            admission.LastName = request.LastName;
            admission.Email = request.Email;
            admission.Mobile = request.Mobile;
            admission.CourseName = request.CourseName;
            admission.Gender = request.Gender;
            admission.DateOfBirth = request.DateOfBirth;
            admission.FatherName = request.FatherName;
            admission.MotherName = request.MotherName;
            admission.Address = request.Address;
            admission.City = request.City;
            admission.State = request.State;
            admission.PostalCode = request.PostalCode;
            admission.PreviousQualification = request.PreviousQualification;
            admission.PreviousPercentage = request.PreviousPercentage;
            admission.ApplicationStatus = request.ApplicationStatus;
            admission.UserId = request.UserId;
            admission.ModifiedDate = DateTime.UtcNow;

            await _admissionRepository.UpdateAsync(admission);

            return new UpdateAdmissionResponse
            {
                IsSuccess = true,
                Id = admission.Id,
                Message = "Admission updated successfully."
            };
        }
    }
}
