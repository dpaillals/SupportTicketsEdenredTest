using SupportTickets.Domain.Enums;

namespace SupportTickets.Application.DTOs.Tickets
{
    public sealed class UpdateTicketRequestDto
    {
        public string Title { get; init; } = string.Empty;
        
        public string Description { get; init; } = string.Empty;
        
        public Priority Priority { get; init; }
    }
}
