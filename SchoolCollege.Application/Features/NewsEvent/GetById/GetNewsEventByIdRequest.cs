using MediatR;
namespace SchoolCollege.Application.Features.NewsEvent.GetById
{
    public class GetNewsEventByIdRequest : IRequest<GetNewsEventByIdResponse> { public string Id { get; set; } = string.Empty; }
}