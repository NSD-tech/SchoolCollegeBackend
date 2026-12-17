using MediatR;

namespace SchoolCollege.Application.Features.Contact.Delete
{
    public class DeleteContactRequest : IRequest<DeleteContactResponse>
    {
        public string Id { get; set; } = string.Empty;
    }
}