using MediatR;
using SchoolCollege.Application.Repository;
namespace SchoolCollege.Application.Features.NewsEvent.GetById
{
    public class GetNewsEventByIdHandler : IRequestHandler<GetNewsEventByIdRequest, GetNewsEventByIdResponse>
    {
        private readonly INewsEventRepository _repository;
        public GetNewsEventByIdHandler(INewsEventRepository repository) => _repository = repository;
        public async Task<GetNewsEventByIdResponse> Handle(GetNewsEventByIdRequest request, CancellationToken cancellationToken)
        {
            var item = await _repository.GetByIdAsync(request.Id);
            return item == null
                ? new GetNewsEventByIdResponse { IsSuccess = false, Message = "News/Event not found." }
                : new GetNewsEventByIdResponse { IsSuccess = true, Message = "News/Event retrieved successfully.", Data = item };
        }
    }
}