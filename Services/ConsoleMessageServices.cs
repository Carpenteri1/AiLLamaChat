using AiLLamaChat.Constants;
using AiLLamaChat.Enum;

namespace AiLLamaChat.Services;

public class ConsoleMessageServices : IConsoleMessageServices
{
    public string Input { get; set; } = string.Empty;

    public void Output(string message)
    {
        if (message.Contains(StringsCollection.UserAlias))
        {
            ((IConsoleMessageServices)this).SetConsoleColor(MessageType.Output);
            Console.Write(message + ": ");
        }
        else
        {
            ((IConsoleMessageServices)this).SetConsoleColor(MessageType.AssistantOutput);
            if (message.Contains("\n\n"))
            {
                message = message.Replace("\n"," ");
                message = message.Insert(message.Length, "\n");
            }
          
            Console.Write(message);
        }
    }
    
    public void InputLine()
    {
        ((IConsoleMessageServices)this).SetConsoleColor(MessageType.Input);
        Input = Console.ReadLine() ?? string.Empty;
    }
}