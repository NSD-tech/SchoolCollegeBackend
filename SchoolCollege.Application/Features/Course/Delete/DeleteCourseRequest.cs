using MediatR;
namespace SchoolCollege.Application.Features.Course.Delete
{
    public class DeleteCourseRequest : IRequest<DeleteCourseResponse>
    {
        public string Id { get; set; } = string.Empty;
    }
}