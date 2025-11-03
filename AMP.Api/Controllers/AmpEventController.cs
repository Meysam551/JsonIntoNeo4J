using AMP.Application.Events;
using AMP.Shared;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace AMP.Api.Controllers
{
    [ApiController]
    [Route("api/events")]
    public class AmpEventController : Controller
    {
        private readonly IMediator _mediator;

        public AmpEventController(IMediator mediator)
        {
            this._mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> SendJsonString([FromBody] JsonElement input)
        {
            var json = input.GetRawText();
            var result = await _mediator.Send(new CreateEventCommand(json));
            return Ok(result);
        }
    }
}
