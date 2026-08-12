using FluentValidation;
using SupportTickets.Application.DTOs.Tickets;

namespace SupportTickets.Application.Validators.Tickets
{
    public sealed class TicketQueryDtoValidator : AbstractValidator<TicketQueryDto>
    {
        public TicketQueryDtoValidator()
        {
            RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
            RuleFor(x => x.Q).MaximumLength(200);
        }
    }
}
