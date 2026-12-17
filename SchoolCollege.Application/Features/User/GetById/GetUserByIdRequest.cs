using MediatR;

namespace SchoolCollege.Application.Features.User.GetById
{
    public class GetUserByIdRequest : IRequest<GetUserByIdResponse>
    {
        public string Id { get; set; } = string.Empty;
    }
}