using DataGuard.Models.Interfaces;
using DataGuard.Models.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataGuard.Models.Classes
{
    public class Parser :IParser
    {

        public ParserResult Parse(List<string> rows)
        {

            ParserResult result = new ParserResult();
            try
            {
                Dataset dataset = new Dataset();
                string[] keys = rows[0].Split(',');
                for (int i = 1; i < rows.Count; i++)
                {
                    try
                    {
                        string[] values = rows[i].Split(',');
                        Dictionary<string, string> row = Enumerable
                                .Range(0, keys.Length)
                                .ToDictionary(i => keys[i], i => values[i]);
                        result.Record.AddRecord(new Record(row));
                    }
                    catch (IndexOutOfRangeException ex)
                    {
                        result.Errors.Add(ex.Message);
                    }
                }
            }
            catch (IndexOutOfRangeException ex)
            { 
                result.Errors.Add(ex.Message+"the file is empty"); 
            }
            return result;
        }
        public List<string> DeParser(Dataset dataset)
        {
            List<string> rows = new List<string>();
            foreach (Record record in dataset.Records)
            {
                rows.Add(string.Join(',', record.Featuers.Values));
            }
            return rows;
        }
    }
}
