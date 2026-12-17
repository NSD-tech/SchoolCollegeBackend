using MediatR;
using Microsoft.AspNetCore.Mvc;
using SchoolCollege.Application.Features.Contact.Create;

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

        // POST: api/Contact/CreateContact
        [HttpPost("CreateContact")]
        public async Task<IActionResult> CreateContact(
            [FromBody] CreateContactRequest request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }
    }
}