using DataGuard.Models.Interfaces;
using DataGuard.Models.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataGuard.Models.Classes
{
    
    public class CSVLoader : ILoader
    {
        public string Path { get; }
        public CSVLoader(string path)
        {
            Path = path;
        }

        public LoadResult Load()
        {
            LoadResult loadResult = new LoadResult();
            try
            {
                loadResult.Data = File.ReadAllLines(Path).ToList();
                loadResult.ExecutedSuccessfully = true;
            }
            catch (FileNotFoundException ex)
            {
                loadResult.Errors.Add(ex.Message);
            }
            return loadResult;
        }
    }
}
