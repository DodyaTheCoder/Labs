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
using WindowsFormsApp1;
using WpfVooew;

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
            IViewManager view;

            Console.Write("Напишите 1 если хотите остаться в консоли, 2 если хотите пойти на WPF и че-нить другое, если хотите в win forms: ");
            int.TryParse(Console.ReadLine(), out int ans);

            if (ans == 1)
            {
                view = new ConsoleView();
            }
            else if (ans == 2)
            {
                view = new WpfView();
            }
            else
            {
                view = new WinFormsView();
            }

            ViewModelFirst viewModel = new ViewModelFirst(logica, view);
        
            viewModel.BeginApp();
        }
    }
}
