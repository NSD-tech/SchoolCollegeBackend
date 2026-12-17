using MediatR;
using SchoolCollege.Application.Repository;
namespace SchoolCollege.Application.Features.HeroSlide.Update
{
    public class UpdateHeroSlideHandler : IRequestHandler<UpdateHeroSlideRequest, UpdateHeroSlideResponse>
    {
        private readonly IHeroSlideRepository _repository;
        public UpdateHeroSlideHandler(IHeroSlideRepository repository) => _repository = repository;
        public async Task<UpdateHeroSlideResponse> Handle(UpdateHeroSlideRequest request, CancellationToken cancellationToken)
        {
            if (request.EndDate.HasValue && request.StartDate.HasValue && request.EndDate < request.StartDate)
                return new UpdateHeroSlideResponse { IsSuccess = false, Message = "EndDate must be on or after StartDate." };
            var slide = await _repository.GetByIdAsync(request.Id);
            if (slide == null) return new UpdateHeroSlideResponse { IsSuccess = false, Message = "Hero slide not found." };
            slide.Title = request.Title.Trim(); slide.SubTitle = request.SubTitle?.Trim();
            slide.Description = request.Description?.Trim(); slide.ImagePath = request.ImagePath.Trim();
            slide.ButtonText = request.ButtonText?.Trim(); slide.ButtonUrl = request.ButtonUrl?.Trim();
            slide.IsActiveSlide = request.IsActiveSlide; slide.DisplayOrder = request.DisplayOrder;
            slide.StartDate = request.StartDate; slide.EndDate = request.EndDate;
            slide.IsActive = request.IsActive; slide.ModifiedDate = DateTime.UtcNow;
            await _repository.UpdateAsync(slide);
            return new UpdateHeroSlideResponse { IsSuccess = true, Message = "Hero slide updated successfully." };
        }
    }
}