using FitTrack.Business.DTOs.Dto;
using FitTrack.Domain.Entities;
using FitTrack.Domain.Enums;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Business.Validators
{
    public class ChatMessageDtoValidator : AbstractValidator<ChatMessageDto>
    {
        public ChatMessageDtoValidator()
        {
            RuleFor(x => x.Role)
                .NotEmpty()
                .IsInEnum().WithMessage($"Role must be {ChatMessageSenderRole.User.ToString()} or {ChatMessageSenderRole.Assistant.ToString()}.");


            RuleFor(x => x.Content)
                .NotEmpty();
        }
    }
}
