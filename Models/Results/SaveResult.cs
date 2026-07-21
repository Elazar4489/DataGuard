using System;
using System.Collections.Generic;
using System.Text;

namespace DataGuard.Models.Results
{
    public class SaveResult
    {
        public bool ExecutedSuccessfully { get; set; }
        public List<string> Rows { get; set; }
        public List<string> Errors { get; set; }
        public SaveResult(List<string> rows)
        {
            ExecutedSuccessfully = false;
            Rows = rows;
            Errors = new List<string>();
        }
    }
}
