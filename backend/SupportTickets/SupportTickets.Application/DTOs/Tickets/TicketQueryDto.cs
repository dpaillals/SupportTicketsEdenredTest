using SupportTickets.Domain.Enums;

namespace SupportTickets.Application.DTOs.Tickets
{
    public sealed class TicketQueryDto
    {
        public TicketStatus? Status { get; init; }

        public Priority? Priority { get; init; }

        public string? Q { get; init; }

        public int Page { get; init; } = 1;

        public int PageSize { get; init; } = 10;
    }
}
