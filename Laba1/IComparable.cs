using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Лаба1
{
    interface IComparable
    {
        sbyte Compare<T>(T card) where T : GameCard;
    }
}
