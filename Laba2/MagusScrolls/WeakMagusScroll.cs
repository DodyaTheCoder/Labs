using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace Laba2
{
    internal class WeakMagusScroll : MagusScroll
    {
        [Range(0,100)]
        public override int ManaCost { get; set; }
    }
}
