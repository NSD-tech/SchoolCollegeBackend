using HeroSlideEntity = SchoolCollege.Domain.Entities.HeroSlide;
namespace SchoolCollege.Application.Features.HeroSlide.GetAll
{
    public class GetAllHeroSlidesResponse
    {
        public List<HeroSlideEntity> Data { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }
}