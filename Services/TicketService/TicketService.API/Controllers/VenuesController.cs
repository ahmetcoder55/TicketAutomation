using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TicketService.Business.DTOs;
using TicketService.Business.Features.Venues.Commands;
using TicketService.Business.Features.Venues.Queries;

namespace TicketService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VenuesController : ControllerBase
    {
        //Dependency Injection

        private readonly IMediator _mediator;

        public VenuesController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<VenueDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var venues = await _mediator.Send(new GetAllVenuesQuery(),ct);

            return Ok(venues);
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(VenueDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<VenueDto>> GetById(Guid id, CancellationToken ct)
        {
            var venue = await _mediator.Send(new GetVenueByIdQuery(id), ct);
            return venue is null ? NotFound() : Ok(venue);
        }

        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Guid>> Create([FromBody] CreateVenueDto dto, CancellationToken ct)
        {
            var id = await _mediator.Send(new CreateVenueCommand(dto), ct);
            return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateVenueDto dto, CancellationToken ct)
        {
            if (id != dto.Id)
                return BadRequest("Route id ile gövdedeki id uyuşmuyor.");

            var updated = await _mediator.Send(new UpdateVenueCommand(dto), ct);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            var deleted = await _mediator.Send(new DeleteVenueCommand(id), ct);
            return deleted ? NoContent() : NotFound();
        }
    }
}
