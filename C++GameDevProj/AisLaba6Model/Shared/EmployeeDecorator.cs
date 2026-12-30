using AisLaba6Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public class EmployeeDecorator : Employee
    {
        private Employee decor;

        public EmployeeDecorator(Employee decorated) {
            Name = decorated.Name;
            BaseSalary = decorated.BaseSalary;
            BankService = decorated.BankService;
            decor = decorated;
        }

        public override string GetInfo()
        {
            return decor.GetInfo();
        }
    }
}
