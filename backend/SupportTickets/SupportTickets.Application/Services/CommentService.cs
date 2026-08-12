using SupportTickets.Application.DTOs.Comments;
using SupportTickets.Application.Exceptions;
using SupportTickets.Application.Interfaces;
using SupportTickets.Domain.Entities;
using SupportTickets.Domain.Interfaces;

namespace SupportTickets.Application.Services
{

    public sealed class CommentService : ICommentService
    {
        private readonly ITicketRepository _ticketRepository;
        private readonly ICommentRepository _commentRepository;

        public CommentService(ITicketRepository ticketRepository, ICommentRepository commentRepository)
        {
            _ticketRepository = ticketRepository;
            _commentRepository = commentRepository;
        }

        public async Task<IReadOnlyList<CommentResponseDto>> GetByTicketIdAsync(Guid ticketId)
        {
            if (!await _ticketRepository.ExistsAsync(ticketId))
                throw new NotFoundException($"Ticket {ticketId} no existe.");

            var comments = await _commentRepository.GetByTicketIdAsync(ticketId);

            return comments
                .Select(c => new CommentResponseDto
                {
                    Id = c.Id,
                    TicketId = c.TicketId,
                    Text = c.Text,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    CreatedBy = c.CreatedBy
                })
                .ToList();
        }

        public async Task<CommentResponseDto> CreateAsync(Guid ticketId, CreateCommentRequestDto request, string user)
        {
            if (!await _ticketRepository.ExistsAsync(ticketId))
                throw new NotFoundException($"Ticket {ticketId} no existe.");

            var entity = new Comment
            {
                TicketId = ticketId,
                Text = request.Text.Trim(),
                CreatedBy = user,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _commentRepository.AddAsync(entity);

            return new CommentResponseDto
            {
                Id = entity.Id,
                TicketId = entity.TicketId,
                Text = entity.Text,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt,
                CreatedBy = entity.CreatedBy
            };
        }

        public async Task<CommentResponseDto> UpdateAsync(Guid ticketId, Guid commentId, UpdateCommentRequestDto request)
        {
            if (!await _ticketRepository.ExistsAsync(ticketId))
                throw new NotFoundException($"Ticket {ticketId} no existe.");

            var entity = await _commentRepository.GetByIdAsync(commentId)
                ?? throw new NotFoundException($"Comment {commentId} no existe.");

            if (entity.TicketId != ticketId)
                throw new NotFoundException($"Comment {commentId} no pertenece al ticket {ticketId}.");

            entity.Text = request.Text.Trim();
            entity.UpdatedAt = DateTime.UtcNow;

            await _commentRepository.UpdateAsync(entity);

            return new CommentResponseDto
            {
                Id = entity.Id,
                TicketId = entity.TicketId,
                Text = entity.Text,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt,
                CreatedBy = entity.CreatedBy
            };
        }

        public async Task DeleteAsync(Guid ticketId, Guid commentId)
        {
            if (!await _ticketRepository.ExistsAsync(ticketId))
                throw new NotFoundException($"Ticket {ticketId} no existe.");

            var entity = await _commentRepository.GetByIdAsync(commentId)
                ?? throw new NotFoundException($"Comment {commentId} no existe.");

            if (entity.TicketId != ticketId)
                throw new NotFoundException($"Comment {commentId} no pertenece al ticket {ticketId}.");

            await _commentRepository.DeleteAsync(entity);
        }
    }
}
