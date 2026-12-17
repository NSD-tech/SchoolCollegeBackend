using MediatR;
using SchoolCollege.Application.Repository;

namespace SchoolCollege.Application.Features.User.GetById
{
    public class GetUserByIdHandler
        : IRequestHandler<GetUserByIdRequest, GetUserByIdResponse>
    {
        private readonly IUserRepository _userRepository;

        public GetUserByIdHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<GetUserByIdResponse> Handle(
            GetUserByIdRequest request,
            CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.Id);

            if (user == null || !user.IsActive)
            {
                return null!;
            }

            return new GetUserByIdResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Mobile = user.Mobile,
                Role = user.Role,
                Address = user.Address,
                City = user.City,
                State = user.State,
                Country = user.Country,
                PostalCode = user.PostalCode,
                Gender = user.Gender,
                IsActive = user.IsActive
            };
        }
    }
}