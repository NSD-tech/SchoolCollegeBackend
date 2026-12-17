using MediatR;
using System.ComponentModel.DataAnnotations;

namespace SchoolCollege.Application.Features.Contact.Update
{
    public class UpdateContactRequest : IRequest<UpdateContactResponse>
    {
        [Required]
        public string Id { get; set; } = string.Empty;

        [MaxLength(30)]
        public string? Status { get; set; }

        [MaxLength(2000)]
        public string? AdminReply { get; set; }
    }
}