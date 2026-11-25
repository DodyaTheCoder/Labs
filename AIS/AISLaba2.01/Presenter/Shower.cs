using Adaptive;
using Logica;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presenter
{
    public class Shower : IShower
    {
        public void instantiate(IMainLogic logica, Action<int[]> drawmeth, Action<Dictionary<string, Action>> han) {
            logica.SubscribeDraw(drawmeth);
            logica.SubscribeHandleKeys(han);

            logica.StartGame();
        }
    }
}
