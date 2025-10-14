using AiLLamaChat.Enum;
using LLama.Common;

namespace AiLLamaChat.Services;

public interface IConsoleMessageServices
{
    public string Input { get; set; }
    void SetConsoleColor(MessageType type)
    {
        switch (type)
        {
            case MessageType.Input:
                Console.ForegroundColor = ConsoleColor.Green;
                break;
            case MessageType.Output:
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                break;
            case MessageType.Error:
                Console.ForegroundColor = ConsoleColor.Red;
                break;
            case MessageType.AssistantOutput:
                Console.ForegroundColor = ConsoleColor.Yellow;
                break;
        }
    }

    public void Output(string message);
    public void InputLine();
}