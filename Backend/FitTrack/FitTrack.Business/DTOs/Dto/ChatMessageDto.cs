using FitTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Business.DTOs.Dto
{
    public class ChatMessageDto
    {
        public ChatMessageSenderRole Role { get; set; }
        public string Content { get; set; }
    }
}
