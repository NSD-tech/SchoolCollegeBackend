using MediatR;
using SchoolCollege.Application.Repository;

namespace SchoolCollege.Application.Features.Contact.GetAll
{
    public class GetAllContactsHandler
        : IRequestHandler<GetAllContactsRequest, GetAllContactsResponse>
    {
        private readonly IContactRepository _repository;

        public GetAllContactsHandler(IContactRepository repository)
        {
            _repository = repository;
        }

        public async Task<GetAllContactsResponse> Handle(
            GetAllContactsRequest request, CancellationToken cancellationToken)
        {
            var pageNumber = Math.Max(1, request.PageNumber);
            var pageSize = Math.Clamp(request.PageSize, 1, 100);

            var (contacts, totalCount) = await _repository.GetAllAsync(
                request.Search, request.Status, request.IsActive, pageNumber, pageSize);

            return new GetAllContactsResponse
            {
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                Contacts = contacts.Select(x => new ContactItemResponse
                {
                    Id = x.Id,
                    FullName = x.FullName,
                    Email = x.Email,
                    Mobile = x.Mobile,
                    Subject = x.Subject,
                    Message = x.Message,
                    Status = x.Status,
                    IsReplied = x.IsReplied,
                    RepliedDate = x.RepliedDate,
                    AdminReply = x.AdminReply,
                    CreatedDate = x.CreatedDate,
                    IsActive = x.IsActive
                }).ToList()
            };
        }
    }
}