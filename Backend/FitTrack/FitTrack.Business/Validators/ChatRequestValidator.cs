using FitTrack.Business.DTOs.Requests;
using FluentValidation;

namespace FitTrack.Business.Validators
{
    public class ChatRequestValidator : AbstractValidator<ChatRequest>
    {
        public ChatRequestValidator()
        {
            RuleFor(x => x.Prompt)
                .NotEmpty().WithMessage("Prompt is required.")
                .MaximumLength(1000).WithMessage("Prompt must be 1000 characters or fewer.");
            
            RuleForEach(x => x.History).SetValidator(new ChatMessageDtoValidator());
        }
    }
}
