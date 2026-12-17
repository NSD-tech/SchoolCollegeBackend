using MediatR;
using SchoolCollege.Application.Repository;
namespace SchoolCollege.Application.Features.HeroSlide.Delete
{
    public class DeleteHeroSlideHandler : IRequestHandler<DeleteHeroSlideRequest, DeleteHeroSlideResponse>
    {
        private readonly IHeroSlideRepository _repository;
        public DeleteHeroSlideHandler(IHeroSlideRepository repository) => _repository = repository;
        public async Task<DeleteHeroSlideResponse> Handle(DeleteHeroSlideRequest request, CancellationToken cancellationToken)
        {
            var deleted = await _repository.DeleteAsync(request.Id);
            return deleted
                ? new DeleteHeroSlideResponse { IsSuccess = true, Message = "Hero slide deactivated successfully." }
                : new DeleteHeroSlideResponse { IsSuccess = false, Message = "Hero slide not found or already inactive." };
        }
    }
}