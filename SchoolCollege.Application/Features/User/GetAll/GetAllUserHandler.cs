
using MediatR;
using SchoolCollege.Application.Repository;

namespace SchoolCollege.Application.Features.User.GetAll
{
    public class GetAllUsersHandler
        : IRequestHandler<GetAllUsersRequest, GetAllUsersResponse>
    {
        private readonly IUserRepository _userRepository;

        public GetAllUsersHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<GetAllUsersResponse> Handle(
            GetAllUsersRequest request,
            CancellationToken cancellationToken)
        {
            int pageNumber = Math.Max(1, request.PageNumber);
            int pageSize = Math.Clamp(request.PageSize, 1, 100);

            var result = await _userRepository.GetAllAsync(
                request.Search,
                request.IsActive,
                pageNumber,
                pageSize);

            var users = result.Users.Select(user => new UserInfo
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Mobile = user.Mobile,
                Role = user.Role,
                IsActive = user.IsActive,
                CreatedDate = user.CreatedDate
            }).ToList();

            return new GetAllUsersResponse
            {
                Users = users,
                TotalRecords = result.TotalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(
                    result.TotalCount / (double)pageSize),
                IsSuccess = true,
                Message = "Users retrieved successfully."
            };
        }
    }
}
