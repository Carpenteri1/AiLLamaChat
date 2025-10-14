using AiLLamaChat.Constants;
using AiLLamaChat.Enum;
using AiLLamaChat.Services;
using LLama;
using LLama.Common;
using LLama.Sampling;

namespace AiLLamaChat;

public class ConsoleApp(IFileServices files, IConsoleMessageServices consoleMessageServices)
{
    public async Task RunApp()
    {
        var setup = SetupSession();
        if (setup == null) return;

        var (session, context, model) = setup.Value;

        try
        {
            await SessionStart(session);
        }
        finally
        {
            context.Dispose();
            model.Dispose();
        }
    }

    private async Task SessionStart(ChatSession session)
    {
        InferenceParams inferenceParams = new InferenceParams
        {
            MaxTokens = 5000,
            AntiPrompts = new List<string> { "User" },
            SamplingPipeline = new DefaultSamplingPipeline()
        };
        consoleMessageServices.Output(StringsCollection.ChatStartMessage);
        consoleMessageServices.InputLine();
        try
        {
            while (consoleMessageServices.Input.ToLower() != StringsCollection.ExitCommand)
            {
                await foreach ( 
                               var text
                               in session.ChatAsync(
                                   new ChatHistory.Message(AuthorRole.User, consoleMessageServices.Input),
                                   inferenceParams))
                {
                    consoleMessageServices.Output(text);
                }
                consoleMessageServices.InputLine();
            }
        }
        catch (Exception e)
        {
            consoleMessageServices.Output(e.Message);
        }
    }
    private (ChatSession session, LLamaContext context, LLamaWeights model)? SetupSession()
    {
        string modelPath = files.GetModelFile().FullName;
        if (string.IsNullOrEmpty(modelPath))
        {
            consoleMessageServices.Output(StringsCollection.ModelNotFound);
            return null;
        }

        var parameters = new ModelParams(modelPath)
        {
            ContextSize = 1080
        };

        var model = LLamaWeights.LoadFromFile(parameters); 
        var context = model.CreateContext(parameters);
        var executor = new InteractiveExecutor(context);

        var chatHistory = new ChatHistory();
        chatHistory.AddMessage(AuthorRole.System, StringsCollection.AiInstructions);

        var session = new ChatSession(executor, chatHistory);
        return (session, context, model);
    }
}