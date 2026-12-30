using System;
using System.Collections.Generic;
using System.Text;
using AisLaba6Model;

namespace Shared
{
    public class Manager : Employee
    {
        public override string GetInfo()
        {
            return $"Манагер {Name}" + AddInfo();
        }
    }
}
