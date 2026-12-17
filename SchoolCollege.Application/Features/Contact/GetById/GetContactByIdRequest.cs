using MediatR;

namespace SchoolCollege.Application.Features.Contact.GetById
{
    public class GetContactByIdRequest : IRequest<GetContactByIdResponse>
    {
        public string Id { get; set; } = string.Empty;
    }
}