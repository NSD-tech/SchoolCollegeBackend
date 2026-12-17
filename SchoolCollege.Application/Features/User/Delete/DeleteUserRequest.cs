using MediatR;

namespace SchoolCollege.Application.Features.User.Delete
{
    public class DeleteUserRequest : IRequest<DeleteUserResponse>
    {
        public string Id { get; set; } = string.Empty;
    }
}