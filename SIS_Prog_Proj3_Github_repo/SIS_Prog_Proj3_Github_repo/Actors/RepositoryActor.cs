using Akka.Actor;
using SIS_Prog_Proj3_Github_repo.Messages;
using SIS_Prog_Proj3_Github_repo.Models;
using SIS_Prog_Proj3_Github_repo.Services;

namespace SIS_Prog_Proj3_Github_repo.Actors
{
    public class RepositoryActor : ReceiveActor
    {
        private readonly RepositoryModel _repository;
        private readonly GithubApi _api;
        private readonly IActorRef _languageActor;


        public RepositoryActor(
            RepositoryModel repository,
            GithubApi api,
            IActorRef languageActor)
        {
            _repository = repository;
            _api = api;
            _languageActor = languageActor;


            ReceiveAsync<string>(
                async message =>
                {
                    if (message == "update")
                    {
                        await UpdateCommits();
                    }
                });


            // Prvi update odmah, posle toga svaki minut
            Context.System.Scheduler.ScheduleTellRepeatedly(
                TimeSpan.Zero,
                TimeSpan.FromMinutes(1),
                Self,
                "update",
                Self);
        }



        private async Task UpdateCommits()
        {
            try
            {
                int commits =
                    await _api.GetCommitCount(
                        _repository.Owner,
                        _repository.Name);



                Console.WriteLine(
                    $"Commits {_repository.FullName}: {commits}");



                _languageActor.Tell(
                    new UpdateCommitsMessage(
                        _repository.Name,
                        commits));
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"RepositoryActor ERROR: {ex.Message}");
            }
        }
    }
}