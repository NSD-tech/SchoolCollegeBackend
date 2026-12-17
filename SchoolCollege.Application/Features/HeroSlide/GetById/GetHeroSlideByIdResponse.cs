using HeroSlideEntity = SchoolCollege.Domain.Entities.HeroSlide;
namespace SchoolCollege.Application.Features.HeroSlide.GetById
{
    public class GetHeroSlideByIdResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public HeroSlideEntity? Data { get; set; }
    }
}