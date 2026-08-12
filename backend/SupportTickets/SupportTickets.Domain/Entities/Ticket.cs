using SupportTickets.Domain.Enums;

namespace SupportTickets.Domain.Entities
{
    public class Ticket : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Priority Priority { get; set; }
        public TicketStatus Status { get; set; } = TicketStatus.Open;
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
