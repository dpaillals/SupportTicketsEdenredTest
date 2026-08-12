using SupportTickets.Application.DTOs.Comments;

namespace SupportTickets.Application.Interfaces
{
    public interface ICommentService
    {
        Task<IReadOnlyList<CommentResponseDto>> GetByTicketIdAsync(Guid ticketId);
        Task<CommentResponseDto> CreateAsync(Guid ticketId, CreateCommentRequestDto request, string user);
        Task<CommentResponseDto> UpdateAsync(Guid ticketId, Guid commentId, UpdateCommentRequestDto request);
        Task DeleteAsync(Guid ticketId, Guid commentId);
    }
}
