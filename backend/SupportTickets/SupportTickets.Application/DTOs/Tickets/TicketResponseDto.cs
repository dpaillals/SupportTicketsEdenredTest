using SupportTickets.Domain.Enums;

namespace SupportTickets.Application.DTOs.Tickets
{
    public sealed class TicketResponseDto
    {
        public Guid Id { get; init; }

        public string Title { get; init; } = string.Empty;
        
        public string Description { get; init; } = string.Empty;
        
        public Priority Priority { get; init; }
        
        public TicketStatus Status { get; init; }
        
        public DateTime CreatedAt { get; init; }
        
        public DateTime UpdatedAt { get; init; }
        
        public string CreatedBy { get; init; } = string.Empty;
        
        public int CommentsCount { get; init; }
    }
}
