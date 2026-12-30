using AisLaba6Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public class Engineer : Employee
    {
        public override string GetInfo() {
            return $"Инжинер по кличке {Name}"+AddInfo();
        }
    }
}
