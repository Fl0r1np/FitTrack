using System;
using System.Threading.Tasks;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.Google;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using FitTrack.DataAccess.Repositories.Interfaces;
using FitTrack.Services.Plugins;
using FitTrack.Domain.Entities;
using System.Collections.Generic;

#pragma warning disable SKEXP0070

class Program {
    static async Task Main() {
        var builder = Kernel.CreateBuilder();
        builder.AddGoogleAIGeminiChatCompletion("gemini-3.6-flash", "AQ.Ab8RN6InLpb0tLQ6uyY0QC_ZuGm6yI3rk9HDe-KY5HL5vO0Skw");
        
        var mockWorkoutRepo = new Mock<IWorkoutPlanRepository>();
        var mockExerciseRepo = new Mock<IExerciseRepository>();
        
        builder.Plugins.AddFromObject(new FitnessPlugin(mockWorkoutRepo.Object, mockExerciseRepo.Object));
        
        var kernel = builder.Build();
        var chat = kernel.GetRequiredService<IChatCompletionService>();
        
        var history = new ChatHistory();
        history.AddUserMessage("Give me a pull day workout so that I can finish it in 40 minutes");
        
        var settings = new GeminiPromptExecutionSettings {
            ToolCallBehavior = GeminiToolCallBehavior.AutoInvokeKernelFunctions
        };

        try {
            var res = await chat.GetChatMessageContentAsync(history, settings, kernel);
            Console.WriteLine("SUCCESS WITH FITNESS PLUGIN");
        } catch (Exception ex) {
            Console.WriteLine("ERROR: " + ex.Message);
        }
    }
}
