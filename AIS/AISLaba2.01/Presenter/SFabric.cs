using Adaptive;
using AISLaba2._01;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presenter
{
    public class SFabric : ISFabric
    {
        public IShower createshower() { 
            return new Shower();
        }
    }
}
