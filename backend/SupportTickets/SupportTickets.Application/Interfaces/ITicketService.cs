using SupportTickets.Application.Common;
using SupportTickets.Application.DTOs.Tickets;

namespace SupportTickets.Application.Interfaces
{
    public interface ITicketService
    {
        Task<PagedResult<TicketResponseDto>> GetTicketsAsync(TicketQueryDto query);
        Task<TicketResponseDto> GetByIdAsync(Guid id);
        Task<TicketResponseDto> CreateAsync(CreateTicketRequestDto request, string user);
        Task<TicketResponseDto> UpdateAsync(Guid id, UpdateTicketRequestDto request);
        Task<TicketResponseDto> UpdateStatusAsync(Guid id, UpdateTicketStatusRequestDto request);
    }
}
