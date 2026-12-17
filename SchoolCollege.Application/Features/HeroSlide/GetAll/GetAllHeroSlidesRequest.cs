using MediatR;
namespace SchoolCollege.Application.Features.HeroSlide.GetAll
{
    public class GetAllHeroSlidesRequest : IRequest<GetAllHeroSlidesResponse>
    {
        public string? Search { get; set; }
        public bool? IsActiveSlide { get; set; }
        public bool? IsActive { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}