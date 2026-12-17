using MediatR;
using Microsoft.AspNetCore.Mvc;
using SchoolCollege.Application.Features.Facility.Create;
using SchoolCollege.Application.Features.Facility.GetAll;
using SchoolCollege.Application.Features.Facility.GetById;
using SchoolCollege.Application.Features.Facility.Update;
using SchoolCollege.Application.Features.Facility.Delete;
namespace SchoolCollegeBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FacilityController : ControllerBase
    {
        private readonly IMediator _mediator;
        public FacilityController(IMediator mediator) => _mediator = mediator;
        [HttpPost("CreateFacility")]
        public async Task<IActionResult> CreateFacility([FromBody] CreateFacilityRequest request) => Ok(await _mediator.Send(request));
        [HttpGet("GetAllFacilities")]
        public async Task<IActionResult> GetAllFacilities([FromQuery] GetAllFacilitiesRequest request) => Ok(await _mediator.Send(request));
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFacilityById(string id)
        {
            var response = await _mediator.Send(new GetFacilityByIdRequest { Id = id });
            return response.IsSuccess ? Ok(response) : NotFound(response);
        }
        [HttpPut("UpdateFacility")]
        public async Task<IActionResult> UpdateFacility([FromBody] UpdateFacilityRequest request)
        {
            var response = await _mediator.Send(request);
            return response.IsSuccess ? Ok(response) : NotFound(response);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFacility(string id)
        {
            var response = await _mediator.Send(new DeleteFacilityRequest { Id = id });
            return response.IsSuccess ? Ok(response) : NotFound(response);
        }
    }
}