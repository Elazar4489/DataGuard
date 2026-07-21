using DataGuard.Models.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataGuard.Models.Results
{
    internal class ParserResult
    {
        public bool ExecutedSuccessfully { get; }
        public List<string> Errors { get; }
        public List<Record> Record { get; set; }
        public ParserResult()
        {
            ExecutedSuccessfully = false;
            Errors = new List<string>();
            Record = new List<Record>();
        }
    }
}
