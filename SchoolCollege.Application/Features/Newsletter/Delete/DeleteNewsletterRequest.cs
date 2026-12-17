using MediatR;
namespace SchoolCollege.Application.Features.Newsletter.Delete
{
    public class DeleteNewsletterRequest : IRequest<DeleteNewsletterResponse> { public string Id { get; set; } = string.Empty; }
}