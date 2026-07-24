using DataGuard.Models.Classes;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DataGuard.Models.Results
{
    public class LoadResult
    {
        public bool ExecutedSuccessfully { get; set; }
        public List<string> Errors { get; set; }
        public List<string> Data { get; set; }

        public LoadResult()
        {
            ExecutedSuccessfully = false;
            Errors = new List<string>();
            Data = new List<string> ();
        }
    }
}
