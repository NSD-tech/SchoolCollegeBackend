using MediatR;
namespace SchoolCollege.Application.Features.Newsletter.Unsubscribe
{
    public class UnsubscribeNewsletterRequest : IRequest<UnsubscribeNewsletterResponse> { public Guid Token { get; set; } }
}