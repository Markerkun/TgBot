using TelegramBot.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddSingleton<BotService>();
builder.Services.AddSingleton<CommandService>();
builder.Services.AddSingleton<QuoteService>();
builder.Services.AddSingleton<TaskService>();
builder.Services.AddSingleton<QuartzService>();
builder.Services.AddSingleton<AiService>();

var app = builder.Build();

app.MapControllers();

app.Run();