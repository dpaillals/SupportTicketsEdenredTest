namespace SupportTickets.Application.DTOs.Comments
{
    public sealed class CommentResponseDto
    {
        public Guid Id { get; init; }

        public Guid TicketId { get; init; }

        public string Text { get; init; } = string.Empty;

        public DateTime CreatedAt { get; init; }

        public DateTime UpdatedAt { get; init; }

        public string CreatedBy { get; init; } = string.Empty;
    }
}
