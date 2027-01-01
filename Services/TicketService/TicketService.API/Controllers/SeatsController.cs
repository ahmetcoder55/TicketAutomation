using MediatR;
using Microsoft.AspNetCore.Mvc;
using TicketService.Business.DTOs;
using TicketService.Business.Features.Seats;
using TicketService.Business.Features.Seats.Commands;
using TicketService.Business.Features.Seats.Queries;

namespace TicketService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SeatsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SeatsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<SeatDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<SeatDto>>> GetAll(CancellationToken ct)
        {
            var seats = await _mediator.Send(new GetAllSeatsQuery(), ct);
            return Ok(seats);
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(SeatDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<SeatDto>> GetById(Guid id, CancellationToken ct)
        {
            var seat = await _mediator.Send(new GetSeatByIdQuery(id), ct);
            return seat is null ? NotFound() : Ok(seat);
        }

        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Guid>> Create([FromBody] CreateSeatDto dto, CancellationToken ct)
        {
            var id = await _mediator.Send(new CreateSeatCommand(dto), ct);
            return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateSeatDto dto, CancellationToken ct)
        {
            if (id != dto.Id)
                return BadRequest("Route id ile gövdedeki id uyuşmuyor.");

            var updated = await _mediator.Send(new UpdateSeatCommand(dto), ct);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            var deleted = await _mediator.Send(new DeleteSeatCommand(id), ct);
            return deleted ? NoContent() : NotFound();
        }
    }
}