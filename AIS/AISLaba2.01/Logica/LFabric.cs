using Adaptive;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    public class LFabric : ILFabric
    {
        public IMainLogic createlogic(ILFabric fab) {
            return new MainLogic(fab);
        }
    }
}
