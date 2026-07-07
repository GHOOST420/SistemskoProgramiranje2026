using Akka.Actor;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using SIS_Prog_Proj3_Github_repo.Messages;
using SIS_Prog_Proj3_Github_repo.Models;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using SIS_Prog_Proj3_Github_repo.Services;

namespace SIS_Prog_Proj3_Github_repo.Services
{
    public class GithubRxService : BackgroundService
    {
        private readonly IHttpClientFactory _factory;
        private readonly IActorRef _supervisor;
        private readonly IConfiguration _configuration;

        public GithubRxService(
            IHttpClientFactory factory,
            IActorRef supervisor,
            IConfiguration configuration)
        {
            _factory = factory;
            _supervisor = supervisor;
            _configuration = configuration;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var client = _factory.CreateClient();

            var api = new GithubApi(client, _configuration);
            Observable
                .Timer(
                    TimeSpan.Zero,
                    TimeSpan.FromSeconds(30),
                    TaskPoolScheduler.Default)

                            .SelectMany(async _ =>
                {
                    try
                    {
                        var languages = new[]
                        {
                            "CSharp",
                            "Java",
                            "Python"
                        };

                        var repositories = new List<RepositoryModel>();

                        foreach (var lang in languages)
                        {
                            var repos = await api.GetRepositories(lang);
                            repositories.AddRange(repos);
                        }

                        return repositories;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"RX ERROR: {ex.Message}");
                        return new List<RepositoryModel>();
                    }
                })

                .SelectMany(repos => repos)

                .Where(repo => repo.Stars > 0)

                .Subscribe(
                    repo =>
                    {
                        Console.WriteLine($"RX -> Actor: {repo.FullName}");

                        _supervisor.Tell(new RepositoryMessage(repo));
                    },
                    ex =>
                    {
                        Console.WriteLine($"RX STREAM ERROR: {ex.Message}");
                    });

            return Task.CompletedTask;
        }
    }
}