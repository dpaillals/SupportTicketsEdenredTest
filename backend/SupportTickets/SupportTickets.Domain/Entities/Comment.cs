namespace SupportTickets.Domain.Entities
{
    public class Comment : BaseEntity
    {
        public Guid TicketId { get; set; }
        public string Text { get; set; } = string.Empty;
        public Ticket Ticket { get; set; } = null!;
    }
}
