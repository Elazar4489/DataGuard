using DataGuard.Models.Classes;
using DataGuard.Models.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataGuard.Models.Interfaces
{
    internal interface IParser
    {
        ParserResult Parse();
    }
}
