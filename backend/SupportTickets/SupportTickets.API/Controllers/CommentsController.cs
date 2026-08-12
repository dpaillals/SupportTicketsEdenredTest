using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using SupportTickets.API.Controllers.Servicios;
using SupportTickets.Application.DTOs.Comments;
using SupportTickets.Application.Interfaces;

namespace SupportTickets.API.Controllers
{
    [ApiController]
    [Route("api/tickets/{ticketId:guid}/comments")]
    public sealed class CommentsController : ControllerBase
    {
        private readonly ICommentService _commentService;
        private readonly ICurrentUserService _currentUserService;
        private readonly IValidator<CreateCommentRequestDto> _createValidator;
        private readonly IValidator<UpdateCommentRequestDto> _updateValidator;

        public CommentsController(
            ICommentService commentService,
            ICurrentUserService currentUserService,
            IValidator<CreateCommentRequestDto> createValidator,
            IValidator<UpdateCommentRequestDto> updateValidator)
        {
            _commentService = commentService;
            _currentUserService = currentUserService;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<CommentResponseDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByTicketId(Guid ticketId)
        {
            var result = await _commentService.GetByTicketIdAsync(ticketId);
            return Ok(result);
        }

        [HttpPost]
        [ProducesResponseType(typeof(CommentResponseDto), StatusCodes.Status201Created)]
        public async Task<IActionResult> Create(Guid ticketId, [FromBody] CreateCommentRequestDto request)
        {
            await _createValidator.ValidateAndThrowAsync(request);
            var user = _currentUserService.GetCurrentUser();
            var created = await _commentService.CreateAsync(ticketId, request, user);
            return StatusCode(StatusCodes.Status201Created, created);
        }

        [HttpPut("{commentId:guid}")]
        [ProducesResponseType(typeof(CommentResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(Guid ticketId, Guid commentId, [FromBody] UpdateCommentRequestDto request)
        {
            await _updateValidator.ValidateAndThrowAsync(request);
            var updated = await _commentService.UpdateAsync(ticketId, commentId, request);
            return Ok(updated);
        }

        [HttpDelete("{commentId:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid ticketId, Guid commentId)
        {
            await _commentService.DeleteAsync(ticketId, commentId);
            return NoContent();
        }
    }
}
