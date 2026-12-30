using AisLaba6Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public class EnglishGradeDecor : EmployeeDecorator
    {
        private DateOnly data;
        private string name;

        public EnglishGradeDecor(Employee decorated, string name, DateOnly date) : base(decorated) { 
            data = date;
            this.name = name;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $"\n\nCертификат {name} от {data} подтверждает знанение английского на уровне интермедиэйт.";
        }
    }
}
