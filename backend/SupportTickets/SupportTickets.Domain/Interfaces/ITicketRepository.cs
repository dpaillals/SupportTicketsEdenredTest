using SupportTickets.Domain.Entities;
using SupportTickets.Domain.Enums;

namespace SupportTickets.Domain.Interfaces
{
    public interface ITicketRepository
    {
        Task AddAsync(Ticket ticket);
        Task<bool> ExistsAsync(Guid id);
        Task<(IEnumerable<Ticket> Items, int Total)> GetAllAsync(TicketStatus? status, Priority? priority, string? q, int page, int pageSize);
        Task<Ticket?> GetByIdAsync(Guid id);
        Task UpdateAsync(Ticket ticket);
    }
}
