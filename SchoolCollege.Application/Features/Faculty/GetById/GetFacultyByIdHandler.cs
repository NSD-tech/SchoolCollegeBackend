using MediatR;
using SchoolCollege.Application.Repository;

namespace SchoolCollege.Application.Features.Faculty.GetById
{
    public class GetFacultyByIdHandler : IRequestHandler<GetFacultyByIdRequest, GetFacultyByIdResponse>
    {
        private readonly IFacultyRepository _repository;
        public GetFacultyByIdHandler(IFacultyRepository repository) => _repository = repository;

        public async Task<GetFacultyByIdResponse> Handle(GetFacultyByIdRequest request, CancellationToken cancellationToken)
        {
            var faculty = await _repository.GetByIdAsync(request.Id);
            return faculty == null
                ? new GetFacultyByIdResponse { IsSuccess = false, Message = "Faculty member not found." }
                : new GetFacultyByIdResponse { IsSuccess = true, Message = "Faculty member retrieved successfully.", Data = faculty };
        }
    }
}