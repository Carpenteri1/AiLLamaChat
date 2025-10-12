using AiLLamaChat.Constants;
using AiLLamaChat.Services;
using LLama;
using LLama.Common;
using LLama.Sampling;

namespace AiLLamaChat;

public class ConsoleApp(IFileServices files)
{
    public async void RunApp()
    {
        string modelPath = files.GetModelFile().FullName;
        if (modelPath == null)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(StringsCollection.ModelNotFound);
            return;
        }
            
        var parameters = new ModelParams(modelPath)
        {
            ContextSize = 1080
        };
        using var model = LLamaWeights.LoadFromFile(parameters);
        using var context = model.CreateContext(parameters);
        var executor = new InteractiveExecutor(context);

        var chatHistory = new ChatHistory();
        chatHistory.AddMessage(AuthorRole.System, StringsCollection.AiInstructions);
        ChatSession session = new(executor, chatHistory);

        InferenceParams inferenceParams = new InferenceParams()
        {
            MaxTokens = 5000,
            AntiPrompts = new List<string> { "User:" },
            SamplingPipeline = new DefaultSamplingPipeline()
        };

        Console.ForegroundColor = ConsoleColor.DarkMagenta;
        Console.Write(StringsCollection.ChatStartMessage);
        Console.ForegroundColor = ConsoleColor.Green;
        string userInput = Console.ReadLine() ?? "";
        while (userInput != "exit")
        {
            await foreach (var text in session.ChatAsync(
                               new ChatHistory.Message(AuthorRole.User, userInput), inferenceParams))
            {
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.Write(text);
            }
            Console.ForegroundColor = ConsoleColor.Green;
            userInput = Console.ReadLine() ?? "";
        }
    }
}