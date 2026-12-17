using MediatR;
namespace SchoolCollege.Application.Features.HeroSlide.GetById
{
    public class GetHeroSlideByIdRequest : IRequest<GetHeroSlideByIdResponse> { public string Id { get; set; } = string.Empty; }
}