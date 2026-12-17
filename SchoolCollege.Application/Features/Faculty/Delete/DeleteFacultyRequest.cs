using MediatR;

namespace SchoolCollege.Application.Features.Faculty.Delete
{
    public class DeleteFacultyRequest : IRequest<DeleteFacultyResponse>
    {
        public string Id { get; set; } = string.Empty;
    }
}