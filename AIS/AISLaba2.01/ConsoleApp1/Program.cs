using Adaptive;
using AISLaba2._01;
using BDAccess;
using ConsoleApp1;
using Logica;
using Ninject;
using Presenter3;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Presenter3;

namespace Presenter
{
    internal static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            IKernel kernel = new StandardKernel(new AppModule());

            string nick = File.ReadAllText(@"C:\Users\User\Desktop\Программирование\лабы\Labs\AIS\AISLaba2.01\nick.txt");
            kernel.Bind<IUnitOfWork>().To<UnitOfWork>().WithConstructorArgument("nick", nick);
            kernel.Bind<IMainLogic>().To<MainLogic>().WithConstructorArgument("nick", nick);

            IMainLogic logica = kernel.Get<IMainLogic>();
            IViewManager view = new ConsoleViewManager();

            ViewModelFirst viewModel = new ViewModelFirst(logica, view);
        
            viewModel.BeginApp();
        }
    }
}
