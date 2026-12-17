using MediatR;
using SchoolCollege.Application.Repository;
namespace SchoolCollege.Application.Features.HeroSlide.GetById
{
    public class GetHeroSlideByIdHandler : IRequestHandler<GetHeroSlideByIdRequest, GetHeroSlideByIdResponse>
    {
        private readonly IHeroSlideRepository _repository;
        public GetHeroSlideByIdHandler(IHeroSlideRepository repository) => _repository = repository;
        public async Task<GetHeroSlideByIdResponse> Handle(GetHeroSlideByIdRequest request, CancellationToken cancellationToken)
        {
            var slide = await _repository.GetByIdAsync(request.Id);
            return slide == null
                ? new GetHeroSlideByIdResponse { IsSuccess = false, Message = "Hero slide not found." }
                : new GetHeroSlideByIdResponse { IsSuccess = true, Message = "Hero slide retrieved successfully.", Data = slide };
        }
    }
}