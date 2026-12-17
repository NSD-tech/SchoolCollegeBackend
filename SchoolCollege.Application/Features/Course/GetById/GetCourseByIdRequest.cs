using MediatR;
namespace SchoolCollege.Application.Features.Course.GetById
{
    public class GetCourseByIdRequest : IRequest<GetCourseByIdResponse>
    {
        public string Id { get; set; } = string.Empty;
    }
}