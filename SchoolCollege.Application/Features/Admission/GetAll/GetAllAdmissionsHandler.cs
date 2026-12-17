
using MediatR;
using SchoolCollege.Application.Repository;

namespace SchoolCollege.Application.Features.Admission.GetAll
{
    public class GetAllAdmissionsHandler
        : IRequestHandler<GetAllAdmissionsRequest, GetAllAdmissionsResponse>
    {
        private readonly IAdmissionRepository _admissionRepository;

        public GetAllAdmissionsHandler(
            IAdmissionRepository admissionRepository)
        {
            _admissionRepository = admissionRepository;
        }

        public async Task<GetAllAdmissionsResponse> Handle(
            GetAllAdmissionsRequest request,
            CancellationToken cancellationToken)
        {
            int pageNumber = Math.Max(1, request.PageNumber);
            int pageSize = Math.Clamp(request.PageSize, 1, 100);

            var result = await _admissionRepository.GetAllAsync(
                request.Search,
                request.ApplicationStatus,
                request.IsActive,
                pageNumber,
                pageSize);

            return new GetAllAdmissionsResponse
            {
                Admissions = result.Admissions.Select(x =>
                    new AdmissionItemResponse
                    {
                        Id = x.Id,
                        FirstName = x.FirstName,
                        LastName = x.LastName,
                        Email = x.Email,
                        Mobile = x.Mobile,
                        CourseName = x.CourseName,
                        Gender = x.Gender,
                        DateOfBirth = x.DateOfBirth,
                        FatherName = x.FatherName,
                        MotherName = x.MotherName,
                        Address = x.Address,
                        City = x.City,
                        State = x.State,
                        PostalCode = x.PostalCode,
                        PreviousQualification = x.PreviousQualification,
                        PreviousPercentage = x.PreviousPercentage,
                        ApplicationStatus = x.ApplicationStatus,
                        ApplicationDate = x.ApplicationDate,
                        IsActive = x.IsActive,
                        UserId = x.UserId
                    }).ToList(),

                TotalCount = result.TotalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
    }
}
