using SupportTickets.Domain.Entities;

namespace SupportTickets.Domain.Interfaces
{
    public interface ICommentRepository
    {
        Task AddAsync(Comment comment);
        Task<IEnumerable<Comment>> GetByTicketIdAsync(Guid ticketId);
        Task<Comment?> GetByIdAsync(Guid id);
        Task UpdateAsync(Comment comment);
        Task DeleteAsync(Comment comment);
    }
}
