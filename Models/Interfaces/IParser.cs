using DataGuard.Models.Classes;
using DataGuard.Models.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataGuard.Models.Interfaces
{
    public interface IParser
    {
        ParserResult Parse(List<string> rows);
        List<string> DeParser(Dataset dataset);
    }
}
