using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adaptive
{
    public interface IMainLogic
    {
        void SubscribeDraw(Action<int[]> drawmeth);
        void SubscribeHandleKeys(Action<Dictionary<string, Action>> han);
        void StartGame();
    }
}
