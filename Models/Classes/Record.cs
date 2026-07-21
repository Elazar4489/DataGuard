using System;
using System.Collections.Generic;
using System.Text;

namespace DataGuard.Models.Classes
{
    public class Record
    {
        public Dictionary<string, string> Featuers{ get; }
        public string? Label { get; set; }
        public Record(Dictionary<string, string> featuers, string? label = null) 
        {
            Featuers = featuers;
            Label = label; 
        }
    }
}
