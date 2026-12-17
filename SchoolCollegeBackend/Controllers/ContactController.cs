using MediatR;
using Microsoft.AspNetCore.Mvc;
using SchoolCollege.Application.Features.Contact.Create;
using SchoolCollege.Application.Features.Contact.GetAll;
using SchoolCollege.Application.Features.Contact.GetById;
using SchoolCollege.Application.Features.Contact.Update;
using SchoolCollege.Application.Features.Contact.Delete;

namespace SchoolCollegeBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ContactController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("CreateContact")]
        public async Task<IActionResult> CreateContact([FromBody] CreateContactRequest request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpGet("GetAllContacts")]
        public async Task<IActionResult> GetAllContacts([FromQuery] GetAllContactsRequest request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetContactById(string id)
        {
            var response = await _mediator.Send(new GetContactByIdRequest { Id = id });
            if (!response.IsSuccess) return NotFound(response);
            return Ok(response);
        }

        [HttpPut("UpdateContact")]
        public async Task<IActionResult> UpdateContact([FromBody] UpdateContactRequest request)
        {
            var response = await _mediator.Send(request);
            if (!response.IsSuccess) return NotFound(response);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContact(string id)
        {
            var response = await _mediator.Send(new DeleteContactRequest { Id = id });
            if (!response.IsSuccess) return NotFound(response);
            return Ok(response);
        }
    }
}