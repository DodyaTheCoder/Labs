using AisLaba6Model;
using Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public class Ucheniy : Employee
    {
        public override string GetInfo()
        {
            return $"{Name} ученый в говне моченый."+AddInfo();
        }
    }
}
