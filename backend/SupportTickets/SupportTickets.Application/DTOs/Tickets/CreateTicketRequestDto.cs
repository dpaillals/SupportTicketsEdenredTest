using SupportTickets.Application.DTOs.Comments;
using SupportTickets.Domain.Enums;

namespace SupportTickets.Application.DTOs.Tickets
{
    public sealed class CreateTicketRequestDto
    {
        public string Title { get; init; } = string.Empty;
        
        public string Description { get; init; } = string.Empty;
        
        public Priority Priority { get; init; }

        public IReadOnlyList<CreateCommentRequestDto> Comments { get; init; } = [];
    }
}
