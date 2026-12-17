
using MediatR;
using SchoolCollege.Application.Repository;

namespace SchoolCollege.Application.Features.Admission.GetById
{
    public class GetAdmissionByIdHandler
        : IRequestHandler<GetAdmissionByIdRequest, GetAdmissionByIdResponse>
    {
        private readonly IAdmissionRepository _admissionRepository;

        public GetAdmissionByIdHandler(
            IAdmissionRepository admissionRepository)
        {
            _admissionRepository = admissionRepository;
        }

        public async Task<GetAdmissionByIdResponse> Handle(
            GetAdmissionByIdRequest request,
            CancellationToken cancellationToken)
        {
            var admission = await _admissionRepository.GetByIdAsync(request.Id);

            if (admission == null)
            {
                return new GetAdmissionByIdResponse
                {
                    IsSuccess = false,
                    Message = "Admission record not found."
                };
            }

            return new GetAdmissionByIdResponse
            {
                IsSuccess = true,
                Message = "Admission details retrieved successfully.",
                Id = admission.Id,
                FirstName = admission.FirstName,
                LastName = admission.LastName,
                Email = admission.Email,
                Mobile = admission.Mobile,
                CourseName = admission.CourseName,
                Gender = admission.Gender,
                DateOfBirth = admission.DateOfBirth,
                FatherName = admission.FatherName,
                MotherName = admission.MotherName,
                Address = admission.Address,
                City = admission.City,
                State = admission.State,
                PostalCode = admission.PostalCode,
                PreviousQualification = admission.PreviousQualification,
                PreviousPercentage = admission.PreviousPercentage,
                ApplicationStatus = admission.ApplicationStatus,
                ApplicationDate = admission.ApplicationDate,
                IsActive = admission.IsActive,
                UserId = admission.UserId
            };
        }
    }
}
