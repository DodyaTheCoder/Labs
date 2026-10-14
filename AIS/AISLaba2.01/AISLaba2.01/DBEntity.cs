using AISLaba2._01;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDAccess
{
    public class DBEntity : Idomain {
        public int id { get; set; }
        public string nick { get; set; }
        public string data { get; set; }
    }
}
