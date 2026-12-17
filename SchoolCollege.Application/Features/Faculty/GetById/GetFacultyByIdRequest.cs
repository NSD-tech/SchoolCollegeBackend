using MediatR;

namespace SchoolCollege.Application.Features.Faculty.GetById
{
    public class GetFacultyByIdRequest : IRequest<GetFacultyByIdResponse>
    {
        public string Id { get; set; } = string.Empty;
    }
}