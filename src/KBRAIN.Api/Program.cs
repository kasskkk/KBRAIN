using KBRAIN.Api.Contracts;
using KBRAIN.Api.Mapping;
using KBRAIN.Application;
using KBRAIN.Application.Chat;
using KBRAIN.Infrastructure;
using KBRAIN.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddApplication(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

app.UseHttpsRedirection();

app.MapPost("/api/chat", async (AskRequest request, ChatService chatService, CancellationToken cancellationToken) =>
{
    var history = ChatHistoryMapper.ToChatMessages(request.History);
    var answer = await chatService.AskAsync(request.Question, history, cancellationToken);
    return TypedResults.Ok(new AskResponse(answer));
});

app.MapPost("/api/chat/stream", (AskRequest request, ChatService chatService, CancellationToken cancellationToken) =>
{
    var history = ChatHistoryMapper.ToChatMessages(request.History);
    var answer = chatService.StreamAsync(request.Question, history, cancellationToken);
    return TypedResults.ServerSentEvents(answer);
});

app.Run();
