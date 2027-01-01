using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TicketService.Business.DTOs;
using TicketService.Business.Features.Events.Commands;
using TicketService.Business.Features.Events.Queries;

namespace TicketService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EventsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<EventDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<EventDto>>> GetAll(CancellationToken ct)
        {
            var events = await _mediator.Send(new GetAllEventsQuery(), ct);
            return Ok(events);
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(EventDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EventDto>> GetById(Guid id, CancellationToken ct)
        {
            var ev = await _mediator.Send(new GetEventByIdQuery(id), ct);
            return ev is null ? NotFound() : Ok(ev);
        }

        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Guid>> Create([FromBody] CreateEventDto dto, CancellationToken ct)
        {
            var id = await _mediator.Send(new CreateEventCommand(dto), ct);
            return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateEventDto dto, CancellationToken ct)
        {
            if (id != dto.Id)
                return BadRequest("Route id ile gövdedeki id uyuşmuyor.");

            var updated = await _mediator.Send(new UpdateEventCommand(dto), ct);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            var deleted = await _mediator.Send(new DeleteEventCommand(id), ct);
            return deleted ? NoContent() : NotFound();
        }


    }
}
