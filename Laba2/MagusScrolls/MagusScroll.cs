using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba2
{
    internal class MagusScroll
    {
        private static int S_count = 0;

        [Hide]
        public int Id { get; set; }

        public virtual int ManaCost { get; set; }

        public string ScrollName { get; set; }

        public MagusScroll() {
            Id = S_count;
            S_count++;
        }
    }
}
