using MediatR;
using SchoolCollege.Application.Repository;
using NewsEventEntity = SchoolCollege.Domain.Entities.NewsEvent;
namespace SchoolCollege.Application.Features.NewsEvent.Create
{
    public class CreateNewsEventHandler : IRequestHandler<CreateNewsEventRequest, CreateNewsEventResponse>
    {
        private readonly INewsEventRepository _repository;
        public CreateNewsEventHandler(INewsEventRepository repository) => _repository = repository;
        public async Task<CreateNewsEventResponse> Handle(CreateNewsEventRequest request, CancellationToken cancellationToken)
        {
            if (request.EndDate.HasValue && request.EndDate < request.EventDate)
                throw new ArgumentException("EndDate must be on or after EventDate.");
            var item = new NewsEventEntity {
                Title = request.Title.Trim(), Description = request.Description.Trim(),
                Category = request.Category?.Trim(), ImagePath = request.ImagePath?.Trim(),
                EventDate = request.EventDate, EndDate = request.EndDate, Venue = request.Venue?.Trim(),
                OrganizedBy = request.OrganizedBy?.Trim(), IsPublished = request.IsPublished,
                IsFeatured = request.IsFeatured, CreatedDate = DateTime.UtcNow, IsActive = true
            };
            await _repository.AddAsync(item);
            return new CreateNewsEventResponse { Id = item.Id, Title = item.Title, Message = "News/Event created successfully." };
        }
    }
}