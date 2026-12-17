using MediatR;
using SchoolCollege.Application.Repository;
namespace SchoolCollege.Application.Features.Newsletter.GetById
{
    public class GetNewsletterByIdHandler : IRequestHandler<GetNewsletterByIdRequest, GetNewsletterByIdResponse>
    {
        private readonly INewsletterRepository _repository;
        public GetNewsletterByIdHandler(INewsletterRepository repository) => _repository = repository;
        public async Task<GetNewsletterByIdResponse> Handle(GetNewsletterByIdRequest request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetByIdAsync(request.Id);
            return item == null
                ? new GetNewsletterByIdResponse { IsSuccess = false, Message = "Newsletter subscriber not found." }
                : new GetNewsletterByIdResponse { IsSuccess = true, Message = "Subscriber retrieved successfully.", Data = item };
        }
    }
}