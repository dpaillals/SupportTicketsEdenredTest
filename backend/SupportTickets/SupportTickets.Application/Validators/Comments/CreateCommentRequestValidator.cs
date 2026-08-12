using FluentValidation;
using SupportTickets.Application.DTOs.Comments;

namespace SupportTickets.Application.Validators.Comments
{
    public sealed class CreateCommentRequestValidator : AbstractValidator<CreateCommentRequestDto>
    {
        public CreateCommentRequestValidator()
        {
            RuleFor(x => x.Text).NotEmpty().Length(2, 1000);
        }
    }
}
