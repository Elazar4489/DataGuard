using DataGuard.Models.Interfaces;
using DataGuard.Models.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataGuard.Models.Classes
{
    public class Saver : ISaver
    {
        public string Path { get; set; }
        public Saver(string path)
        {
            Path = path;
        }
        public SaveResult Save(List<string> rows)
        {
            SaveResult result = new SaveResult();
            try
            {
                File.AppendAllLines(Path, rows);
                result.ExecutedSuccessfully = true;
            }
            catch { result.Errors.Add("Saving to file was filde"); }
            return result;
        }
    }
}
