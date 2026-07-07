using Akka.Actor;
using Microsoft.Extensions.Configuration;
using SIS_Prog_Proj3_Github_repo.Messages;

namespace SIS_Prog_Proj3_Github_repo.Actors
{
    public class SupervisorActor : ReceiveActor
    {
        private readonly Dictionary<string, IActorRef> _languages;

        private readonly IConfiguration _configuration;



        public SupervisorActor(
            IConfiguration configuration)
        {
            _configuration = configuration;

            _languages = new();



            Receive<RepositoryMessage>(
                message =>
                {
                    var repo = message.Repository;


                    Console.WriteLine(
                        $"Supervisor received: {repo.FullName}");



                    if (!_languages.ContainsKey(repo.Language))
                    {

                        var languageActor =
                            Context.ActorOf(
                                Props.Create(
                                    () =>
                                    new LanguageActor(
                                        repo.Language,
                                        _configuration)),
                                repo.Language);



                        _languages.Add(
                            repo.Language,
                            languageActor);

                    }



                    _languages[repo.Language]
                        .Tell(message);

                });





            Receive<GetRepositoriesMessage>(
                message =>
                {

                    if (_languages.TryGetValue(
                        message.Language,
                        out var actor))
                    {

                        actor.Forward(message);

                    }
                    else
                    {

                        Sender.Tell(
                            new RepositoryResponse(
                                new List<Models.RepositoryModel>(),
                                new Dictionary<string, int>()));

                    }

                });

        }

    }
}