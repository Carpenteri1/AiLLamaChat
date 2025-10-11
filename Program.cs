using LLama;
using LLama.Common;
using LLama.Sampling;

string modelPath = "/Users/niclastimle/Repos/AiLLamaChat/ModelFiles/Qwen3-4B-Instruct-2507-IQ4_NL.gguf"; // change it to your own model path.

var parameters = new ModelParams(modelPath)
{
    ContextSize = 2048
};
using var model = LLamaWeights.LoadFromFile(parameters);
using var context = model.CreateContext(parameters);
var executor = new InteractiveExecutor(context);

var chatHistory = new ChatHistory();
ChatSession session = new(executor, chatHistory);

InferenceParams inferenceParams = new InferenceParams()
{
    MaxTokens = 256,
    AntiPrompts = new List<string> { "User:" },

    SamplingPipeline = new DefaultSamplingPipeline()
};

Console.ForegroundColor = ConsoleColor.DarkMagenta;
Console.Write("The chat session has started.\nUser: ");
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