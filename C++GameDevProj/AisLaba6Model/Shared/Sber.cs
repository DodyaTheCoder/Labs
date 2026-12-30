using AisLaba6Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public class Sber : IBankService
    {
        public string Name() {
            return "Сбербанк";
        }

        public double CalculateSalary(double salary) { 
            return salary*0.99;
        }
    }
}
