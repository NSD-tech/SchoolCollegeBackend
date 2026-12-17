
using MediatR;

namespace SchoolCollege.Application.Features.Admission.Delete
{
    public class DeleteAdmissionRequest : IRequest<DeleteAdmissionResponse>
    {
        public string Id { get; set; } = string.Empty;
    }
}
