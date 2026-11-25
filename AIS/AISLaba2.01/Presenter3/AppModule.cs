using Adaptive;
using Logica;
using Ninject.Modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presenter
{
    public class AppModule : NinjectModule
    {
        public override void Load() {
            Bind<IMainLogic>().To<MainLogic>();
        }
    }
}
