using MediatR;
namespace SchoolCollege.Application.Features.HeroSlide.Delete
{
    public class DeleteHeroSlideRequest : IRequest<DeleteHeroSlideResponse> { public string Id { get; set; } = string.Empty; }
}