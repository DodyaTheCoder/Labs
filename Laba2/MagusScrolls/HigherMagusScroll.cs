using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba2
{
    internal class HigherMagusScroll : MagusScroll
    {
        [Range(0,1000)]
        public override int ManaCost { get; set; }
    }
}
