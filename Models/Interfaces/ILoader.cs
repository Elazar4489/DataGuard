using DataGuard.Models.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataGuard.Models.Interfaces
{
    public interface ILoader
    {
        LoadResult Load();
    }
}
