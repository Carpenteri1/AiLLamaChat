using AiLLamaChat.Configurations;
using AiLLamaChat.Constants;

namespace AiLLamaChat.Services;

public class FileServices : IFileServices
{
    public FileInfo? GetModelFile()
    {
        var directory = new DirectoryInfo(FilePaths.AiModelFilePath);
        return directory.GetFiles().FirstOrDefault(file => file.Extension == StringsCollection.GgufFileExtension);
    }
}