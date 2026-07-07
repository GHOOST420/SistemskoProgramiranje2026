using Microsoft.Extensions.Configuration;
using SIS_Prog_Proj3_Github_repo.Models;
using System.Net.Http.Headers;
using System.Text.Json;
using SIS_Prog_Proj3_Github_repo.Services;

namespace SIS_Prog_Proj3_Github_repo.Services
{
    public class GithubApi
    {
        private readonly HttpClient _client; 


        public GithubApi(
            HttpClient client,
            IConfiguration configuration)
        {
            _client = client;


            _client.DefaultRequestHeaders.UserAgent.Clear();

            _client.DefaultRequestHeaders.UserAgent.Add(
                new ProductInfoHeaderValue(
                    "GithubRxAkka",
                    "1.0"));



            var token = configuration["GitHub:Token"];


            if (!string.IsNullOrEmpty(token))
            {
                _client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        token);
            }
        }



        // ==========================================
        // PRETRAGA REPOZITORIJUMA PO JEZIKU
        // ==========================================

        public async Task<List<RepositoryModel>> GetRepositories(
            string language)
        {

            var url =
                $"https://api.github.com/search/repositories?q=language:{language}&sort=stars&per_page=30";


            var response =
                await _client.GetAsync(url);



            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(
                    $"GitHub API error: {response.StatusCode}");
            }



            var json =
                await response.Content.ReadAsStringAsync();



            using var doc =
                JsonDocument.Parse(json);



            var repositories =
                new List<RepositoryModel>();



            if (!doc.RootElement.TryGetProperty(
                "items",
                out var items))
            {
                return repositories;
            }



            foreach (var item in items.EnumerateArray())
            {

                repositories.Add(
                    new RepositoryModel
                    {
                        Name =
                            item.GetProperty("name")
                            .GetString() ?? "",


                        FullName =
                            item.GetProperty("full_name")
                            .GetString() ?? "",


                        Owner =
                            item.GetProperty("owner")
                            .GetProperty("login")
                            .GetString() ?? "",


                        Language =
                            language,


                        Url =
                            item.GetProperty("html_url")
                            .GetString() ?? "",


                        Stars =
                            item.GetProperty("stargazers_count")
                            .GetInt32(),


                        Forks =
                            item.GetProperty("forks_count")
                            .GetInt32()

                    });
            }


            return repositories;
        }




        // ==========================================
        // BROJ COMMITOVA ZA REPOZITORIJUM
        // ==========================================

        public async Task<int> GetCommitCount(
            string owner,
            string repo)
        {

            var url =
                $"https://api.github.com/repos/{owner}/{repo}/commits?per_page=1";



            var response =
                await _client.GetAsync(url);



            if (!response.IsSuccessStatusCode)
            {
                return 0;
            }



            // GitHub pagination header
            if (response.Headers.TryGetValues(
                "Link",
                out var headers))
            {

                var link =
                    headers.FirstOrDefault();



                if (link != null)
                {

                    var last =
                        link.Split(',')
                            .FirstOrDefault(x =>
                                x.Contains("rel=\"last\""));



                    if (last != null)
                    {

                        var page =
                            last.Split("page=")
                                .Last()
                                .Split('>')
                                .First();



                        if (int.TryParse(
                            page,
                            out int count))
                        {
                            return count;
                        }
                    }
                }
            }



            // ako nema pagination header
            var json =
                await response.Content.ReadAsStringAsync();



            using var doc =
                JsonDocument.Parse(json);



            if (doc.RootElement.ValueKind ==
                JsonValueKind.Array)
            {
                return doc.RootElement.GetArrayLength();
            }



            return 0;
        }
    }
}