using AisLaba6Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public class Gasprom : IBankService
    {
        public string Name()
        {
            return "Газпромбанк";
        }

        public double CalculateSalary(double salary)
        {
            return salary * 0.985;
        }
    }
}
