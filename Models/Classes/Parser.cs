using DataGuard.Models.Interfaces;
using DataGuard.Models.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataGuard.Models.Classes
{
    public class Parser :IParser
    {
        public LoadResult Row { get; }
        public Parser(LoadResult row)
        {
            Row = row;
        }

        //public ParserResult Parse()
        //{
        //    ParserResult result = new ParserResult();
        //    try
        //    {
        //        Record record = new Record(Row.)
        //    }
        //}
    }
}
