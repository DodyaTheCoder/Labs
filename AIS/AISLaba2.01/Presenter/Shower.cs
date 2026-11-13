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
        public void instantiate(ILFabric fab, Action<int[]> drawmeth, Action<Dictionary<string, Action>> han) {
            IMainLogic logica = fab.createlogic(fab);

            logica.SubscribeDraw(drawmeth);
            logica.SubscribeHandleKeys(han);

            logica.StartGame();
        }
    }
}
