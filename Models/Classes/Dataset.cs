using System;
using System.Collections.Generic;
using System.Text;

namespace DataGuard.Models.Classes
{
    public class Dataset
    {
        public List<Record> Records { get; }
        public Dataset() 
        { 
            Records = new List<Record>(); 
        }
        public void AddRecord(Record record)
        {
            Records.Add(record);
        }
    }
}
