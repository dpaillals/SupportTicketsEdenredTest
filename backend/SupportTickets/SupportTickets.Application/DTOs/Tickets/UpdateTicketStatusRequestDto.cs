using SupportTickets.Domain.Enums;

namespace SupportTickets.Application.DTOs.Tickets
{
    public sealed class UpdateTicketStatusRequestDto
    {
        public TicketStatus Status { get; init; }
    }
}