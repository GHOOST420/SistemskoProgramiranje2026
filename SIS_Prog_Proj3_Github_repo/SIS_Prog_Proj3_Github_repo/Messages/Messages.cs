using SIS_Prog_Proj3_Github_repo.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SIS_Prog_Proj3_Github_repo.Messages
{
    public class RepositoryMessage
    {
        public RepositoryModel Repository { get; }


        public RepositoryMessage(RepositoryModel repository)
        {
            Repository = repository;
        }
    }



    // ======================================
    // WEB -> AKTOR
    // zahtev za jezik
    // npr. CSharp, Java, Python
    // ======================================

    public class GetRepositoriesMessage
    {
        public string Language { get; }


        public GetRepositoriesMessage(string language)
        {
            Language = language;
        }
    }



    // ======================================
    // AKTOR -> WEB
    // odgovor korisniku
    // ======================================

    public class RepositoryResponse
    {
        public List<RepositoryModel> Repositories { get; }


        public Dictionary<string, int> Authors { get; }


        public RepositoryResponse(
            List<RepositoryModel> repositories,
            Dictionary<string, int> authors)
        {
            Repositories = repositories;
            Authors = authors;
        }
    }



    // ======================================
    // AKTOR INTERNI UPDATE
    // kada se osvežavaju commitovi
    // ======================================

    public class UpdateCommitsMessage
    {
        public string RepositoryName { get; }


        public int CommitCount { get; }


        public UpdateCommitsMessage(
            string repositoryName,
            int commitCount)
        {
            RepositoryName = repositoryName;
            CommitCount = commitCount;
        }
    }
}
