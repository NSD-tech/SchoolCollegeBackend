
using MediatR;
using Microsoft.AspNetCore.Mvc;
using SchoolCollege.Application.Features.Admission.Create;
using SchoolCollege.Application.Features.Admission.GetAll;
using SchoolCollege.Application.Features.Admission.GetById;
using SchoolCollege.Application.Features.Admission.Update;
using SchoolCollege.Application.Features.Admission.Delete;

namespace SchoolCollegeBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdmissionController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AdmissionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // CREATE ADMISSION
        // POST: api/Admission/CreateAdmission
        [HttpPost("CreateAdmission")]
        public async Task<IActionResult> CreateAdmission(
            [FromBody] CreateAdmissionRequest request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        // GET ALL ADMISSIONS
        // GET: api/Admission/GetAllAdmissions
        [HttpGet("GetAllAdmissions")]
        public async Task<IActionResult> GetAllAdmissions(
            [FromQuery] GetAllAdmissionsRequest request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        // GET ADMISSION BY ID
        // GET: api/Admission/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAdmissionById(string id)
        {
            var response = await _mediator.Send(
                new GetAdmissionByIdRequest { Id = id });

            if (!response.IsSuccess)
                return NotFound(response);

            return Ok(response);
        }

        // UPDATE ADMISSION
        // PUT: api/Admission/UpdateAdmission
        [HttpPut("UpdateAdmission")]
        public async Task<IActionResult> UpdateAdmission(
            [FromBody] UpdateAdmissionRequest request)
        {
            var response = await _mediator.Send(request);

            if (!response.IsSuccess)
                return NotFound(response);

            return Ok(response);
        }

        // DELETE ADMISSION (SOFT DELETE)
        // DELETE: api/Admission/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAdmission(string id)
        {
            var response = await _mediator.Send(
                new DeleteAdmissionRequest { Id = id });

            if (!response.IsSuccess)
                return NotFound(response);

            return Ok(response);
        }
    }
}
