using FitTrack.Business.DTOs.Requests;
using FitTrack.Business.DTOs.Responses;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace FitTrack.Services.Interfaces
{
    public interface IChatbotService
    {
        /// <summary>
        /// Gets a chat response from the chatbot service based on the provided user ID and chat request.
        /// </summary>
        /// <param name="userId">
        /// A unique identifier for the user making the request. This ID is used to personalize the chat response and maintain context across multiple interactions.
        /// </param>
        /// <param name="request">
        /// A ChatRequest object containing the user's prompt and any relevant chat history. 
        /// </param>
        /// <param name="cancellationToken">
        /// A CancellationToken that can be used to cancel the operation if needed. 
        /// </param>
        /// <returns>
        /// Returns a Task that represents the asynchronous operation. The task result contains a ChatResponseDto object with the chatbot's response message and any additional data.
        /// </returns>
        Task<ChatResponseDto> GetChatResponseAsync(Guid userId, ChatRequest request, CancellationToken cancellationToken = default);
    }
}
