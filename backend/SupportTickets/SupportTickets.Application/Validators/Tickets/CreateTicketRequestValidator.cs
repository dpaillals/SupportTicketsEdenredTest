using FluentValidation;
using SupportTickets.Application.DTOs.Comments;
using SupportTickets.Application.DTOs.Tickets;
using SupportTickets.Application.Validators.Comments;

namespace SupportTickets.Application.Validators.Tickets
{
    public sealed class CreateTicketRequestValidator : AbstractValidator<CreateTicketRequestDto>
    {
        public CreateTicketRequestValidator()
        {
            RuleFor(x => x.Title).NotEmpty().Length(5, 120);
            RuleFor(x => x.Description).NotEmpty().Length(10, 2000);
            RuleFor(x => x.Priority).IsInEnum();
            RuleFor(x => x.Comments).NotNull();
            RuleForEach(x => x.Comments).SetValidator(new CreateCommentRequestValidator());
        }
    }
}
