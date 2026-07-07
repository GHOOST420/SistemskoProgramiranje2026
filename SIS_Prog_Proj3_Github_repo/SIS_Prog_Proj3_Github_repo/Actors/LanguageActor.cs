using Akka.Actor;
using Microsoft.Extensions.Configuration;
using SIS_Prog_Proj3_Github_repo.Messages;
using SIS_Prog_Proj3_Github_repo.Models;
using SIS_Prog_Proj3_Github_repo.Services;

namespace SIS_Prog_Proj3_Github_repo.Actors;


public class LanguageActor : ReceiveActor
{
    private readonly string _language;

    private readonly IConfiguration _configuration;


    private readonly List<RepositoryModel> _repositories;


    private readonly Dictionary<string, int> _authors;


    private readonly Dictionary<string, IActorRef> _repositoryActors;



    public LanguageActor(
        string language,
        IConfiguration configuration)
    {
        _language = language;

        _configuration = configuration;


        _repositories =
            new List<RepositoryModel>();


        _authors =
            new Dictionary<string, int>();


        _repositoryActors =
            new Dictionary<string, IActorRef>();



        // Rx -> LanguageActor

        Receive<RepositoryMessage>(
            message =>
            {
                var repo =
                    message.Repository;


                Console.WriteLine(
                    $"LanguageActor({_language}) received {repo.FullName}");



                var exists =
                    _repositories
                    .FirstOrDefault(x =>
                        x.FullName == repo.FullName);



                if (exists == null)
                {
                    _repositories.Add(repo);
                }



                // kreiranje RepositoryActor-a

                if (!_repositoryActors.ContainsKey(repo.Name))
                {

                    var api =
                        new GithubApi(
                            new HttpClient(),
                            _configuration);



                    var repoActor =
                        Context.ActorOf(
                            Props.Create(
                                () =>
                                new RepositoryActor(
                                    repo,
                                    api,
                                    Self)),
                            repo.Name);



                    _repositoryActors.Add(
                        repo.Name,
                        repoActor);



                    // pokreni dohvat commitova

                    repoActor.Tell("update");
                }

            });




        // Web -> LanguageActor

        Receive<GetRepositoriesMessage>(
            message =>
            {

                var response =
                    new RepositoryResponse(
                        _repositories.ToList(),
                        new Dictionary<string, int>(
                            _authors));


                Sender.Tell(response);

            });





        // RepositoryActor -> LanguageActor

        Receive<UpdateCommitsMessage>(
            message =>
            {

                var repo =
                    _repositories
                    .FirstOrDefault(x =>
                        x.Name ==
                        message.RepositoryName);



                if (repo != null)
                {

                    repo.CommitCount =
                        message.CommitCount;



                    if (!_authors.ContainsKey(repo.Owner))
                    {
                        _authors[repo.Owner] = 0;
                    }



                    repo.CommitCount = message.CommitCount;


                    _authors[repo.Owner] =
                        _repositories
                            .Where(r => r.Owner == repo.Owner)
                            .Sum(r => r.CommitCount);



                    Console.WriteLine(
                        $"Updated {repo.Name}: {message.CommitCount} commits");

                }

            });
    }
}