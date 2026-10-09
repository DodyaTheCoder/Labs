using AISLaba2._01;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDAccess
{
    public class DBREntity : Idomain
    {
        public int Id { get; set; }
        public string Nickname { get; set; }
        public int TopScore { get; set; }

    }
}
