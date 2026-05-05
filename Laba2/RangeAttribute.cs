using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba2
{
    [AttributeUsage(AttributeTargets.Property)]
    internal class RangeAttribute : Attribute
    {
        public int Smaller {  get; set; }
        public int Higher { get; set; }

        public RangeAttribute(int Smaller, int Higher) { 
            if (Higher < Smaller) {
                throw new ArgumentOutOfRangeException(nameof(Higher), "Сначало нижняя граница, потом верхняя. Разве не очевидно?");
            }
            
            this.Smaller = Smaller;
            this.Higher = Higher;
        }
    }
}
