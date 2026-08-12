using SupportTickets.Application.Common;
using SupportTickets.Application.DTOs.Comments;
using SupportTickets.Application.DTOs.Tickets;
using SupportTickets.Application.Exceptions;
using SupportTickets.Application.Interfaces;
using SupportTickets.Domain.Entities;
using SupportTickets.Domain.Enums;
using SupportTickets.Domain.Interfaces;

namespace SupportTickets.Application.Services
{

    public sealed class TicketService : ITicketService
    {
        private readonly ITicketRepository _ticketRepository;

        public TicketService(ITicketRepository ticketRepository)
        {
            _ticketRepository = ticketRepository;
        }

        public async Task<PagedResult<TicketResponseDto>> GetTicketsAsync(TicketQueryDto query)
        {
            var (items, total) = await _ticketRepository.GetAllAsync(
                query.Status, query.Priority, query.Q, query.Page, query.PageSize);

            return new PagedResult<TicketResponseDto>
            {
                Items = items.Select(MapTicket).ToList(),
                Total = total,
                Page = query.Page,
                PageSize = query.PageSize
            };
        }

        public async Task<TicketResponseDto> GetByIdAsync(Guid id)
        {
            var ticket = await _ticketRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Ticket {id} no existe.");

            return MapTicket(ticket);
        }

        public async Task<TicketResponseDto> CreateAsync(CreateTicketRequestDto request, string user)
        {
            var comments = request.Comments ?? Array.Empty<CreateCommentRequestDto>();

            var entity = new Ticket
            {
                Title = request.Title.Trim(),
                Description = request.Description.Trim(),
                Priority = request.Priority,
                Status = TicketStatus.Open,
                CreatedBy = user,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Comments = comments.Select(comment => new Comment
                {
                    Text = comment.Text.Trim(),
                    CreatedBy = user,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }).ToList()
            };

            await _ticketRepository.AddAsync(entity);
            return MapTicket(entity);
        }

        public async Task<TicketResponseDto> UpdateAsync(Guid id, UpdateTicketRequestDto request)
        {
            var entity = await _ticketRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Ticket {id} no existe.");

            entity.Title = request.Title.Trim();
            entity.Description = request.Description.Trim();
            entity.Priority = request.Priority;
            entity.UpdatedAt = DateTime.UtcNow;

            await _ticketRepository.UpdateAsync(entity);
            return MapTicket(entity);
        }

        public async Task<TicketResponseDto> UpdateStatusAsync(Guid id, UpdateTicketStatusRequestDto request)
        {
            var entity = await _ticketRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Ticket {id} no existe.");

            if (!IsValidTransition(entity.Status, request.Status))
                throw new ConflictException($"Transicion invalida: {entity.Status} -> {request.Status}");

            entity.Status = request.Status;
            entity.UpdatedAt = DateTime.UtcNow;

            await _ticketRepository.UpdateAsync(entity);
            return MapTicket(entity);
        }

        private static bool IsValidTransition(TicketStatus current, TicketStatus next)
        {
            return (current, next) switch
            {
                (TicketStatus.Open, TicketStatus.InProgress) => true,
                (TicketStatus.InProgress, TicketStatus.Resolved) => true,
                (TicketStatus.Resolved, TicketStatus.Closed) => true,
                _ when current == next => true,
                _ => false
            };
        }

        private static TicketResponseDto MapTicket(Ticket t) => new()
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            Priority = t.Priority,
            Status = t.Status,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
            CreatedBy = t.CreatedBy,
            CommentsCount = t.Comments?.Count ?? 0
        };
    }
}
