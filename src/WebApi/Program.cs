using Microsoft.SemanticKernel;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddLogging(x => x.AddConsole().SetMinimumLevel(LogLevel.Trace));

// Cria o kernel do Semantic Kernel com Docker Model Runner (OpenAI-compatible API)
var kernelBuilder = Kernel.CreateBuilder();
kernelBuilder.AddOpenAIChatCompletion(
    modelId: "ai/llama3.1:latest",
    apiKey: "not-needed",
    endpoint: new Uri("http://localhost:12434/engines/llama.cpp/v1")
);

// Registra os serviços no DI container
var kernel = kernelBuilder.Build();
builder.Services.AddSingleton(kernel);

// Registra IChatCompletionService para injeção direta nos controllers
builder.Services.AddSingleton(sp =>
    sp.GetRequiredService<Kernel>().GetRequiredService<Microsoft.SemanticKernel.ChatCompletion.IChatCompletionService>()
);

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
