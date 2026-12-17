using MediatR;
namespace SchoolCollege.Application.Features.NewsEvent.Delete
{
    public class DeleteNewsEventRequest : IRequest<DeleteNewsEventResponse> { public string Id { get; set; } = string.Empty; }
}