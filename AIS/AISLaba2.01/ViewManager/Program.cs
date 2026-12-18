using Adaptive;
using AISLaba2._01;
using BDAccess;
using ConsoleApp1;
using Logica;
using Ninject;
using Presenter;
using Presenter3;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp1;

namespace ViewManager
{
    internal class Program
    {
        private readonly static List<IView> _views = new List<IView>();

        [STAThread]
        static void Main(string[] args)
        {
            Instantiate();

            IKernel kernel = new StandardKernel(new AppModule());

            string nick = File.ReadAllText(@"C:\Users\User\Desktop\Программирование\лабы\Labs\AIS\AISLaba2.01\nick.txt");
            kernel.Bind<IUnitOfWork>().To<UnitOfWork>().WithConstructorArgument("nick", nick);
            kernel.Bind<IMainLogic>().To<MainLogic>().WithConstructorArgument("nick", nick);

            IMainLogic logica = kernel.Get<IMainLogic>();
            IView view = _views[ChooseView()];

            ViewModelFirst viewModel = new ViewModelFirst(logica, view);

            viewModel.BeginApp();
        }

        private static void Instantiate() {
            Console.CursorVisible = false;

            _views.Add(new ConsoleView());
            _views.Add(new WinFormsView());
            _views.Add(new WpfView());
        }

        private static int ChooseView()
        {
            int imous = 0;

            while (true) {
                Console.Clear();
                for (int i = 0; i < _views.Count; i++) { 
                    if (i == imous) { 
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("[" + _views[i].GetType().Name + "]");
                    } else { 
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine(" " + _views[i].GetType().Name + " ");
                    }
                }
                Console.ForegroundColor = ConsoleColor.White;

                ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                ConsoleKey key = keyInfo.Key;

                if (key == ConsoleKey.DownArrow)
                {
                    imous++;
                    if (imous >= _views.Count) imous = 0;
                }
                else if (key == ConsoleKey.UpArrow)
                {
                    imous--;
                    if (imous < 0) imous = _views.Count - 1;
                }
                else if (key == ConsoleKey.Enter)
                {
                    break;
                }
            }

            return imous;
        }
    }
}
