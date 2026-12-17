using MediatR;
namespace SchoolCollege.Application.Features.Newsletter.GetById
{
    public class GetNewsletterByIdRequest : IRequest<GetNewsletterByIdResponse> { public string Id { get; set; } = string.Empty; }
}