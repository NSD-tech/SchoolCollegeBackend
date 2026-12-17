
using MediatR;
using SchoolCollege.Application.Repository;

namespace SchoolCollege.Application.Features.Admission.Delete
{
    public class DeleteAdmissionHandler
        : IRequestHandler<DeleteAdmissionRequest, DeleteAdmissionResponse>
    {
        private readonly IAdmissionRepository _admissionRepository;

        public DeleteAdmissionHandler(
            IAdmissionRepository admissionRepository)
        {
            _admissionRepository = admissionRepository;
        }

        public async Task<DeleteAdmissionResponse> Handle(
            DeleteAdmissionRequest request,
            CancellationToken cancellationToken)
        {
            bool deleted = await _admissionRepository.DeleteAsync(request.Id);

            if (!deleted)
            {
                return new DeleteAdmissionResponse
                {
                    IsSuccess = false,
                    Id = request.Id,
                    Message = "Admission record not found."
                };
            }

            return new DeleteAdmissionResponse
            {
                IsSuccess = true,
                Id = request.Id,
                Message = "Admission deleted successfully."
            };
        }
    }
}
 
