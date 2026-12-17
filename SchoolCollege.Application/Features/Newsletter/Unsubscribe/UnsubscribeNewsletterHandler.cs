using MediatR;
using SchoolCollege.Application.Repository;
namespace SchoolCollege.Application.Features.Newsletter.Unsubscribe
{
    public class UnsubscribeNewsletterHandler : IRequestHandler<UnsubscribeNewsletterRequest, UnsubscribeNewsletterResponse>
    {
        private readonly INewsletterRepository _repository;
        public UnsubscribeNewsletterHandler(INewsletterRepository repository) => _repository = repository;
        public async Task<UnsubscribeNewsletterResponse> Handle(UnsubscribeNewsletterRequest request, CancellationToken cancellationToken)
        {
            if (request.Token == Guid.Empty)
                return new UnsubscribeNewsletterResponse { IsSuccess = false, Message = "A valid unsubscribe token is required." };
            var item = await _repository.GetByUnsubscribeTokenAsync(request.Token);
            if (item == null)
                return new UnsubscribeNewsletterResponse { IsSuccess = false, Message = "Invalid unsubscribe token." };
            if (!item.IsSubscribed)
                return new UnsubscribeNewsletterResponse { IsSuccess = true, Message = "This email is already unsubscribed." };
            item.IsSubscribed = false;
            item.UnsubscribedDate = DateTime.UtcNow;
            item.ModifiedDate = DateTime.UtcNow;
            await _repository.UpdateAsync(item);
            return new UnsubscribeNewsletterResponse { IsSuccess = true, Message = "Unsubscribed successfully." };
        }
    }
}