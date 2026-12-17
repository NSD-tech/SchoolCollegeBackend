using MediatR;
using SchoolCollege.Application.Repository;
using HeroSlideEntity = SchoolCollege.Domain.Entities.HeroSlide;
namespace SchoolCollege.Application.Features.HeroSlide.Create
{
    public class CreateHeroSlideHandler : IRequestHandler<CreateHeroSlideRequest, CreateHeroSlideResponse>
    {
        private readonly IHeroSlideRepository _repository;
        public CreateHeroSlideHandler(IHeroSlideRepository repository) => _repository = repository;
        public async Task<CreateHeroSlideResponse> Handle(CreateHeroSlideRequest request, CancellationToken cancellationToken)
        {
            var slide = new HeroSlideEntity {
                Title = request.Title.Trim(), SubTitle = request.SubTitle?.Trim(),
                Description = request.Description?.Trim(), ImagePath = request.ImagePath.Trim(),
                ButtonText = request.ButtonText?.Trim(), ButtonUrl = request.ButtonUrl?.Trim(),
                IsActiveSlide = request.IsActiveSlide, DisplayOrder = request.DisplayOrder,
                StartDate = request.StartDate, EndDate = request.EndDate,
                CreatedDate = DateTime.UtcNow, IsActive = true
            };
            await _repository.AddAsync(slide);
            return new CreateHeroSlideResponse { Id = slide.Id, Title = slide.Title, ImagePath = slide.ImagePath, Message = "Hero slide created successfully." };
        }
    }
}