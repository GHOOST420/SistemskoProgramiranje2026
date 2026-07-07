using System;
using System.Collections.Generic;
using System.Text;

namespace SIS_Prog_Proj3_Github_repo.Models
{
   public class CommitModel
    {
        public string Sha { get; set; } = "";

        public string Message { get; set; } = "";


        public string Author { get; set; } = "";


        public DateTime Date { get; set; }


        public override string ToString()
        {
            return $"{Author}: {Message}";
        }
    }
}
