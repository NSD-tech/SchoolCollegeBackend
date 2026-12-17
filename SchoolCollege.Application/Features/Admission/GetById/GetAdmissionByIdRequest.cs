
using MediatR;

namespace SchoolCollege.Application.Features.Admission.GetById
{
    public class GetAdmissionByIdRequest
        : IRequest<GetAdmissionByIdResponse>
    {
        public string Id { get; set; } = string.Empty;
    }
}
