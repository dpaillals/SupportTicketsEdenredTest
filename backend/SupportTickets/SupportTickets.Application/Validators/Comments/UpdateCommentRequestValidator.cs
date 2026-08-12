using FluentValidation;
using SupportTickets.Application.DTOs.Comments;

namespace SupportTickets.Application.Validators.Comments
{
    public sealed class UpdateCommentRequestValidator : AbstractValidator<UpdateCommentRequestDto>
    {
        public UpdateCommentRequestValidator()
        {
            RuleFor(x => x.Text).NotEmpty().Length(2, 1000);
        }
    }
}