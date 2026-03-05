using Microsoft.AspNetCore.Mvc;
using TalkingAppMvp.App.Shared.Infrastructure;
using TalkingAppMvp.APP.TalkingApp.API.Extensions;
using TalkingAppMvp.APP.TalkingApp.API.Middlewares;
using TalkingAppMvp.APP.TalkingApp.API.Hubs;

[assembly: ApiController]

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSharedInfrastructure(builder.Configuration);

builder.Services.AddAllServices(builder.Configuration);
builder.Services.AddCORSExtension(builder.Configuration);
builder.Services.AddAuthenticationExtension(builder.Configuration);
builder.Services.AddAuthorization();
builder.Services.AddHangfireExtension(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddSwaggerExtension();
builder.Services.AddHttpClient();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSignalR();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
app.UseMiddleware<HubAuthenticationMiddleware>();

app.UseCors();
app.UseAuthorization();
app.UseStaticFiles();
app.UseSwaggerUI();
app.UseHangfireExtension(builder.Configuration);

app.MapSwagger();
app.MapControllers();
app.MapHub<MessageHub>("/messagehub");

app.UseHttpsRedirection();
app.Run();