using System;
using System.Threading.Tasks;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.Google;

class Program {
    static async Task Main() {
        try {
            var builder = Kernel.CreateBuilder();
            builder.AddGoogleAIGeminiChatCompletion("gemini-1.5-pro", "DUMMY_KEY_1234567890");
            var kernel = builder.Build();
            var response = await kernel.InvokePromptAsync("Hello");
            Console.WriteLine(response);
        } catch (Exception ex) {
            Console.WriteLine("ERROR: " + ex.Message);
        }
    }
}
