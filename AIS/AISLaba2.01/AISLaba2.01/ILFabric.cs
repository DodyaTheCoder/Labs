using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adaptive
{
    public interface ILFabric
    {
        IMainLogic createlogic(ILFabric fab);
    }
}
