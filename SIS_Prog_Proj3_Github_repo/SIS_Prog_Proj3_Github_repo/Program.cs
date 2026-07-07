using Akka.Actor;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SIS_Prog_Proj3_Github_repo.Actors;
using SIS_Prog_Proj3_Github_repo.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var actorSystem = ActorSystem.Create("GithubSystem");
var supervisor = actorSystem.ActorOf(Props.Create(() => new SupervisorActor(builder.Configuration)), "supervisor");

builder.Services.AddSingleton(actorSystem);
builder.Services.AddSingleton(supervisor);

builder.Services.AddHostedService(provider =>
{
    var clientFactory = provider.GetRequiredService<IHttpClientFactory>();
    var configuration = provider.GetRequiredService<IConfiguration>();
    return new GithubRxService(clientFactory, supervisor, configuration);
});

var app = builder.Build();

app.UseCors("AllowReact");
app.UseSwagger();
app.UseSwaggerUI();

app.Use(async (context, next) =>
{
    var start = DateTime.Now;
    Console.WriteLine($"HTTP START: {context.Request.Method} {context.Request.Path}{context.Request.QueryString}");
    await next();
    var duration = DateTime.Now - start;
    Console.WriteLine($"HTTP END: {context.Response.StatusCode} Duration:{duration.TotalMilliseconds}ms");
});

app.MapControllers();
app.Run();