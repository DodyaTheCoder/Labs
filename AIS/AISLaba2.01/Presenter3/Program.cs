using Adaptive;
using AISLaba2._01;
using ConsoleApp1;
using Logica;
using Ninject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp1;

namespace Presenter
{
    internal static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            IKernel kernel = new StandardKernel(new AppModule());

            IMainLogic logica = kernel.Get<MainLogic>();
            IView view;

            Console.Write("Напишите 1 если хотите остаться в консоли и че-нить другое, если хотите в win forms: ");
            int.TryParse(Console.ReadLine(), out int ans);

            if (ans == 1)
            {
                view = new ConsoleView();
            }
            else
            {
                view = new WinFormsView();
            }

            Action<int[]> drawmeth = view.DrawFrame;
            Action<Dictionary<string, Action>> han = view.HandleKeys;
            view.Instantiate();

            logica.SubscribeDraw(drawmeth);
            logica.SubscribeHandleKeys(han);

            logica.StartGame();
        }
    }
}
