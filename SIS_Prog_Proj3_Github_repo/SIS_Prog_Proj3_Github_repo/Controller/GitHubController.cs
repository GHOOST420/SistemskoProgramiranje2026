using Akka.Actor;
using Microsoft.AspNetCore.Mvc;
using SIS_Prog_Proj3_Github_repo.Messages;
using System.Runtime.InteropServices;

namespace GithubRxAkka.Controllers;


[ApiController]
[Route("[controller]")]
public class GithubController : ControllerBase
{

    private readonly IActorRef _supervisor;



    public GithubController(
        IActorRef supervisor)
    {
        _supervisor = supervisor;
    }



    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] string language)
    {

        Console.WriteLine(
            $"HTTP REQUEST: language={language}");



        if (string.IsNullOrWhiteSpace(language))
        {

            Console.WriteLine(
                "ERROR: language parameter missing");


            return BadRequest(
                "Language parameter is required");

        }



        try
        {

            var result =
                await _supervisor.Ask<RepositoryResponse>(
                    new GetRepositoriesMessage(language),
                    TimeSpan.FromSeconds(10));



            Console.WriteLine(
                $"SUCCESS: returned {result.Repositories.Count} repositories");



            return Ok(result);

        }
        catch (Exception ex)
        {

            Console.WriteLine(
                $"REQUEST ERROR: {ex.Message}");


            return StatusCode(
                500,
                ex.Message);

        }

    }

}