using System;
using System.Collections.Generic;
using System.Text;

namespace SIS_Prog_Proj3_Github_repo.Models
{
    public class RepositoryModel
    {
        public string Name { get; set; } = "";

        public string FullName { get; set; } = "";

        public string Owner { get; set; } = "";

        public string Language { get; set; } = "";

        public string Url { get; set; } = "";

        public int Stars { get; set; }

        public int Forks { get; set; }


        
        public int CommitCount { get; set; }


        public override string ToString()
        {
            return $"{FullName} | {Language} | Stars:{Stars} | Commits:{CommitCount}";
        }
    }
}
