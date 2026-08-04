using FitTrack.Business.DTOs.Dto;
using FitTrack.Domain.Entities;
using System;
using System.Collections.Generic;

namespace FitTrack.Business.DTOs.Requests
{
    public class ChatRequest
    {
        public string Prompt { get; set; }
        public List<ChatMessageDto> History { get; set; } = new List<ChatMessageDto>();
    }
}
