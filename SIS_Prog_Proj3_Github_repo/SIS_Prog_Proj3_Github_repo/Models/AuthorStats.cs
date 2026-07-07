using System;
using System.Collections.Generic;
using System.Text;

namespace SIS_Prog_Proj3_Github_repo.Models
{
    public class AuthorStats
    {
        public string Author { get; set; } = "";


        public int TotalCommits { get; set; }


        public List<string> Repositories { get; set; }
            = new();


        public override string ToString()
        {
            return $"{Author}: {TotalCommits} commits";
        }
    }
}
