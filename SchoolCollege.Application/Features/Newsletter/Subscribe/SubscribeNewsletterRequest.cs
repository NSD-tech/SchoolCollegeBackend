using MediatR;
using System.ComponentModel.DataAnnotations;
namespace SchoolCollege.Application.Features.Newsletter.Subscribe
{
    public class SubscribeNewsletterRequest : IRequest<SubscribeNewsletterResponse>
    {
        [Required, EmailAddress, MaxLength(150)] public string Email { get; set; } = string.Empty;
        [MaxLength(150)] public string? FullName { get; set; }
        [MaxLength(100)] public string? Source { get; set; }
    }
}