using AiLLamaChat;
using AiLLamaChat.Services;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddSingleton<IFileServices, FileServices>();
services.AddTransient<ConsoleApp>();

using var provider = services.BuildServiceProvider();
var app = provider.GetRequiredService<ConsoleApp>();
app.RunApp();