using FluentValidation;
using SupportTickets.Application.DTOs.Tickets;

namespace SupportTickets.Application.Validators.Tickets
{
    public sealed class UpdateTicketRequestValidator : AbstractValidator<UpdateTicketRequestDto>
    {
        public UpdateTicketRequestValidator()
        {
            RuleFor(x => x.Title).NotEmpty().Length(5, 120);
            RuleFor(x => x.Description).NotEmpty().Length(10, 2000);
            RuleFor(x => x.Priority).IsInEnum();
        }
    }

    public sealed class UpdateTicketStatusRequestValidator : AbstractValidator<UpdateTicketStatusRequestDto>
    {
        public UpdateTicketStatusRequestValidator()
        {
            RuleFor(x => x.Status).IsInEnum();
        }
    }
}
