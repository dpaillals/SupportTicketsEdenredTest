using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using SupportTickets.API.Controllers.Servicios;
using SupportTickets.Application.Common;
using SupportTickets.Application.DTOs.Tickets;
using SupportTickets.Application.Interfaces;

namespace SupportTickets.API.Controllers
{
    [ApiController]
    [Route("api/tickets")]
    public sealed class TicketsController : ControllerBase
    {
        private readonly ITicketService _ticketService;
        private readonly ICurrentUserService _currentUserService;
        private readonly IValidator<TicketQueryDto> _queryValidator;
        private readonly IValidator<CreateTicketRequestDto> _createValidator;
        private readonly IValidator<UpdateTicketRequestDto> _updateValidator;
        private readonly IValidator<UpdateTicketStatusRequestDto> _statusValidator;

        public TicketsController(
            ITicketService ticketService,
            ICurrentUserService currentUserService,
            IValidator<TicketQueryDto> queryValidator,
            IValidator<CreateTicketRequestDto> createValidator,
            IValidator<UpdateTicketRequestDto> updateValidator,
            IValidator<UpdateTicketStatusRequestDto> statusValidator)
        {
            _ticketService = ticketService;
            _currentUserService = currentUserService;
            _queryValidator = queryValidator;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _statusValidator = statusValidator;
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<TicketResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] TicketQueryDto query)
        {
            await _queryValidator.ValidateAndThrowAsync(query);
            var result = await _ticketService.GetTicketsAsync(query);
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(TicketResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _ticketService.GetByIdAsync(id);
            return Ok(result);
        }

        [HttpPost]
        [ProducesResponseType(typeof(TicketResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateTicketRequestDto request)
        {
            await _createValidator.ValidateAndThrowAsync(request);
            var user = _currentUserService.GetCurrentUser();

            var created = await _ticketService.CreateAsync(request, user);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(TicketResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTicketRequestDto request)
        {
            await _updateValidator.ValidateAndThrowAsync(request);
            var updated = await _ticketService.UpdateAsync(id, request);
            return Ok(updated);
        }

        [HttpPatch("{id:guid}/status")]
        [ProducesResponseType(typeof(TicketResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateTicketStatusRequestDto request)
        {
            await _statusValidator.ValidateAndThrowAsync(request);
            var updated = await _ticketService.UpdateStatusAsync(id, request);
            return Ok(updated);
        }
    }
}
