using System;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.Google;

class Program {
    static void Main() {
        var settings = new GeminiPromptExecutionSettings();
        Console.WriteLine(settings.ToolCallBehavior?.GetType().Name ?? "null");
    }
}
