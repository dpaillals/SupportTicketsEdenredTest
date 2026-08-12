using Microsoft.EntityFrameworkCore;
using SupportTickets.Domain.Entities;
using SupportTickets.Domain.Enums;
using SupportTickets.Domain.Interfaces;
using SupportTickets.Infrastructure.Persistense.Context;

namespace SupportTickets.Infrastructure.Persistense.Repositories
{
    public sealed class TicketRepository : ITicketRepository
    {
        private readonly AppDbContext _db;

        public TicketRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<(IEnumerable<Ticket> Items, int Total)> GetAllAsync(
        TicketStatus? status, Priority? priority, string? q, int page, int pageSize)
        {
            IQueryable<Ticket> query = _db.Tickets.AsNoTracking();

            if (status.HasValue)
                query = query.Where(t => t.Status == status.Value);

            if (priority.HasValue)
                query = query.Where(t => t.Priority == priority.Value);

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim().ToLower();
                query = query.Where(t =>
                    t.Title.ToLower().Contains(term) ||
                    t.Description.ToLower().Contains(term));
            }

            query = query.OrderByDescending(t => t.CreatedAt);

            var total = await query.CountAsync();

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);
        }

        public Task<Ticket?> GetByIdAsync(Guid id)
            => _db.Tickets
                .Include(t => t.Comments.OrderByDescending(c => c.CreatedAt))
                .FirstOrDefaultAsync(t => t.Id == id);

        public async Task AddAsync(Ticket ticket)
        {
            await _db.Tickets.AddAsync(ticket);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Ticket ticket)
        {
            _db.Tickets.Update(ticket);
            await _db.SaveChangesAsync();
        }

        public Task<bool> ExistsAsync(Guid id)
            => _db.Tickets.AnyAsync(t => t.Id == id);
    }
}
