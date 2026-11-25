using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adaptive
{
    public interface IShower
    {
        void instantiate(IMainLogic fab, Action<int[]> drawmeth, Action<Dictionary<string, Action>> han);
    }
}
