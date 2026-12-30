using AisLaba6Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public class ScienceDegreeDecor : EmployeeDecorator
    {
        private string fieldinf;
        private string disstheme;
        private DateOnly date;

        public ScienceDegreeDecor(Employee decorated, string inf, string theme, DateOnly data) : base(decorated)
        {
            fieldinf = inf;
            disstheme = theme;
            date = data;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $"\n\nТема защищенной диссертации: {disstheme}. Защищена {date}\nИнформация об области исследования: {fieldinf}";
        }
    }
}
