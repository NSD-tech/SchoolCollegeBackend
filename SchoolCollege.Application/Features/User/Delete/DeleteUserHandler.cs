using MediatR;
using SchoolCollege.Application.Repository;

namespace SchoolCollege.Application.Features.User.Delete
{
    public class DeleteUserHandler
        : IRequestHandler<DeleteUserRequest, DeleteUserResponse>
    {
        private readonly IUserRepository _userRepository;

        public DeleteUserHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<DeleteUserResponse> Handle(
            DeleteUserRequest request,
            CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.Id);

            if (user == null || !user.IsActive)
            {
                return new DeleteUserResponse
                {
                    IsSuccess = false,
                    Message = "User not found."
                };
            }

            user.IsActive = false;
            user.ModifiedDate = DateTime.UtcNow;

            await _userRepository.UpdateAsync(user);

            return new DeleteUserResponse
            {
                Id = user.Id,
                IsSuccess = true,
                Message = "User deleted successfully."
            };
        }
    }
}