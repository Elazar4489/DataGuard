using DataGuard.Models.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataGuard.Models.Results
{
    public class ParserResult
    {
        public bool ExecutedSuccessfully { get; set; }
        public List<string> Errors { get; set; }
        public Dataset Record { get; set; }
        public ParserResult()
        {
            ExecutedSuccessfully = false;
            Errors = new List<string>();
            Record = new Dataset();
        }
    }
}
